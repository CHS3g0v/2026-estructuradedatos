using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class CerebroIAAvanzada : MonoBehaviour
{
    public bool modoProfesorActivo = true;

    private Stack<Nodo> pilaHistorialPasos = new Stack<Nodo>();
    private LineRenderer lineaRutaOptima;
    private List<LineRenderer> lineasCaminosDescartados = new List<LineRenderer>();

    // Visualización 3D de Nodos y Aristas encima del mapa
    private GameObject contenedorVisualGrafo;
    private Dictionary<Nodo, Renderer> visualesNodos = new Dictionary<Nodo, Renderer>();
    private bool redGrafoConstruida = false;

    // Mapas tácticos internos
    private Dictionary<Nodo, int> distanciaAlFantasma = new Dictionary<Nodo, int>();
    private HashSet<Nodo> nodosCallejon = new HashSet<Nodo>();

    private List<Nodo> ultimaRutaCalculada = new List<Nodo>();
    private Nodo[,] ultimaCuadricula;

    private string estadoActualIA = "ANALIZANDO";
    private int nodosEvaluadosUltimoPaso = 0;
    private double tiempoCalculoMs = 0.0;
    private string resumenComparacionCaminos = "";

    public int totalDecisionesTomadas { get; private set; }
    public int totalNodosAnalizadosPartida { get; private set; }
    public double tiempoTotalCalculoMs { get; private set; }

    private const float ALTURA_NODO = 1.15f;
    private const float ALTURA_LINEA = 1.25f;

    private struct CandidatoRuta
    {
        public Nodo meta;
        public float pesoTotal;
        public int pasos;
        public bool tienePeligro;
        public List<Nodo> camino;
    }

    void Awake()
    {
        lineaRutaOptima = CrearLineRenderer("RutaOptima_Verde", 0.32f, new Color(0f, 1f, 0.35f), Color.cyan);

        for (int i = 0; i < 3; i++)
        {
            LineRenderer lr = CrearLineRenderer("RutaDescartada_" + i, 0.18f, new Color(1f, 0.2f, 0.1f, 0.9f), new Color(1f, 0.6f, 0f, 0.6f));
            lineasCaminosDescartados.Add(lr);
        }
    }

    private LineRenderer CrearLineRenderer(string nombre, float ancho, Color inicio, Color fin, Transform padre = null)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(padre != null ? padre : transform);
        LineRenderer lr = obj.AddComponent<LineRenderer>();
        lr.startWidth = ancho;
        lr.endWidth = ancho;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = inicio;
        lr.endColor = fin;
        lr.positionCount = 0;
        return lr;
    }

    private void ConstruirVisualRedNodos(Nodo[,] cuadricula)
    {
        if (redGrafoConstruida || cuadricula == null) return;

        contenedorVisualGrafo = new GameObject("Visualizacion_Red_Nodos_Grafo");
        Material matBaseNodo = new Material(Shader.Find("Sprites/Default"));
        HashSet<string> aristasDibujadas = new HashSet<string>();

        int filas = cuadricula.GetLength(0);
        int cols = cuadricula.GetLength(1);

        for (int x = 0; x < filas; x++)
        {
            for (int y = 0; y < cols; y++)
            {
                Nodo n = cuadricula[x, y];
                if (n == null) continue;

                GameObject esferaNodo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                esferaNodo.name = $"Nodo_({x},{y})";
                esferaNodo.transform.SetParent(contenedorVisualGrafo.transform);
                esferaNodo.transform.position = n.posicionMundo + new Vector3(0, ALTURA_NODO, 0);
                esferaNodo.transform.localScale = Vector3.one * 0.45f;
                Destroy(esferaNodo.GetComponent<Collider>());

                Renderer rend = esferaNodo.GetComponent<Renderer>();
                rend.material = new Material(matBaseNodo);
                rend.material.color = new Color(0.2f, 0.75f, 1f, 0.65f);
                visualesNodos[n] = rend;

                foreach (Nodo vecino in n.vecinos)
                {
                    string claveA = $"{n.gridX},{n.gridY}-{vecino.gridX},{vecino.gridY}";
                    string claveB = $"{vecino.gridX},{vecino.gridY}-{n.gridX},{n.gridY}";
                    if (aristasDibujadas.Contains(claveA) || aristasDibujadas.Contains(claveB)) continue;

                    aristasDibujadas.Add(claveA);
                    LineRenderer arista = CrearLineRenderer(
                        $"Arista_{claveA}",
                        0.09f,
                        new Color(0.3f, 0.8f, 1f, 0.45f),
                        new Color(0.3f, 0.8f, 1f, 0.45f),
                        contenedorVisualGrafo.transform
                    );
                    arista.positionCount = 2;
                    arista.SetPosition(0, n.posicionMundo + new Vector3(0, ALTURA_NODO, 0));
                    arista.SetPosition(1, vecino.posicionMundo + new Vector3(0, ALTURA_NODO, 0));
                }
            }
        }

        DetectarCallejonesSinSalida(cuadricula);
        redGrafoConstruida = true;
    }

    // Identifica topológicamente todos los pasillos sin salida del grafo
    private void DetectarCallejonesSinSalida(Nodo[,] cuadricula)
    {
        nodosCallejon.Clear();
        bool huboCambios = true;

        while (huboCambios)
        {
            huboCambios = false;
            foreach (Nodo n in cuadricula)
            {
                if (n == null || n.esPuertaSalida || nodosCallejon.Contains(n)) continue;

                int salidasAbiertas = 0;
                foreach (Nodo v in n.vecinos)
                {
                    if (!nodosCallejon.Contains(v))
                        salidasAbiertas++;
                }

                if (salidasAbiertas <= 1)
                {
                    nodosCallejon.Add(n);
                    huboCambios = true;
                }
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            modoProfesorActivo = !modoProfesorActivo;
            if (contenedorVisualGrafo != null)
                contenedorVisualGrafo.SetActive(modoProfesorActivo);

            if (!modoProfesorActivo)
            {
                LimpiarLineas();
                RestaurarColoresPiso(ultimaCuadricula);
            }
        }
    }

    public List<Nodo> ObtenerSiguienteRutaOptima(Nodo[,] cuadricula, Nodo inicio, Nodo nodoFantasma, Nodo nodoSalida)
    {
        if (cuadricula == null || inicio == null) return null;
        ultimaCuadricula = cuadricula;

        if (!redGrafoConstruida)
            ConstruirVisualRedNodos(cuadricula);

        if (pilaHistorialPasos.Count == 0 || pilaHistorialPasos.Peek() != inicio)
            pilaHistorialPasos.Push(inicio);

        Stopwatch cronometro = Stopwatch.StartNew();

        ActualizarMapaDeCalorFantasma(cuadricula, nodoFantasma);
        int nodosEvaluados = EjecutarDijkstraCompleto(cuadricula, inicio);

        List<CandidatoRuta> candidatos = new List<CandidatoRuta>();

        if (nodoSalida != null && nodoSalida.costoAcumulado < float.MaxValue)
        {
            candidatos.Add(ConstruirCandidato(nodoSalida, 0f));
            estadoActualIA = "ESCAPANDO POR PUERTA";
        }
        else
        {
            foreach (Nodo n in cuadricula)
            {
                if (n != null && n.monedaObj != null && n.costoAcumulado < float.MaxValue)
                {
                    int monedasVecinas = 0;
                    foreach (Nodo v in n.vecinos)
                        if (v.monedaObj != null) monedasVecinas++;

                    float bonoRacimo = monedasVecinas * 0.35f;
                    candidatos.Add(ConstruirCandidato(n, bonoRacimo));
                }
            }

            int distActualFantasma = distanciaAlFantasma.TryGetValue(inicio, out int d) ? d : 99;
            estadoActualIA = (distActualFantasma <= 6) ? "EVADIENDO FANTASMA Y TRAMPAS" : "OPTIMIZANDO PESOS EN GRAFO";
        }

        candidatos.Sort((a, b) => a.pesoTotal.CompareTo(b.pesoTotal));

        ultimaRutaCalculada.Clear();
        if (candidatos.Count > 0)
            ultimaRutaCalculada = candidatos[0].camino;

        ConstruirTextoComparacion(candidatos);

        cronometro.Stop();
        nodosEvaluadosUltimoPaso = nodosEvaluados;
        tiempoCalculoMs = cronometro.Elapsed.TotalMilliseconds;
        totalDecisionesTomadas++;
        totalNodosAnalizadosPartida += nodosEvaluados;
        tiempoTotalCalculoMs += tiempoCalculoMs;

        if (modoProfesorActivo)
        {
            if (contenedorVisualGrafo != null) contenedorVisualGrafo.SetActive(true);
            PintarMapaDeCalorEnPiso(cuadricula);
            ActualizarVisualNodosYRutas(cuadricula, candidatos);
        }
        else
        {
            LimpiarLineas();
        }

        return ultimaRutaCalculada;
    }

    private CandidatoRuta ConstruirCandidato(Nodo meta, float bono)
    {
        List<Nodo> ruta = new List<Nodo>();
        bool peligro = false;
        Nodo rastreo = meta;

        while (rastreo != null)
        {
            if (rastreo.peligroFantasma > 0f || nodosCallejon.Contains(rastreo))
                peligro = true;
            ruta.Add(rastreo);
            rastreo = rastreo.nodoPadre;
        }
        ruta.Reverse();

        return new CandidatoRuta
        {
            meta = meta,
            pesoTotal = Mathf.Max(0.1f, meta.costoAcumulado - bono),
            pasos = Mathf.Max(0, ruta.Count - 1),
            tienePeligro = peligro,
            camino = ruta
        };
    }

    private void ConstruirTextoComparacion(List<CandidatoRuta> candidatos)
    {
        if (candidatos.Count == 0)
        {
            resumenComparacionCaminos = "Sin objetivos disponibles.";
            return;
        }

        CandidatoRuta mejor = candidatos[0];
        string texto = "<color=#00FF88>✔ CAMINO ELEGIDO -> Nodo (" + mejor.meta.gridX + "," + mejor.meta.gridY + ") | Peso: " +
                       mejor.pesoTotal.ToString("F1") + " | " + mejor.pasos + " aristas</color>\n";

        int mostrados = 0;
        for (int i = 1; i < candidatos.Count && mostrados < 2; i++)
        {
            if (candidatos[i].camino.Count > 1 && mejor.camino.Count > 1 &&
                candidatos[i].camino[1] == mejor.camino[1] && i < candidatos.Count - 1)
                continue;

            CandidatoRuta alt = candidatos[i];
            string razon = nodosCallejon.Contains(alt.meta) ? "Trampa / Callejón" :
                           (alt.tienePeligro ? "Riesgo de Fantasma" : "Mayor costo/distancia");
            texto += "<color=#FF7755>✘ DESCARTADO -> Nodo (" + alt.meta.gridX + "," + alt.meta.gridY + ") | Peso: " +
                     alt.pesoTotal.ToString("F1") + " | " + alt.pasos + " aristas [" + razon + "]</color>\n";
            mostrados++;
        }

        resumenComparacionCaminos = texto;
    }

    private void ActualizarMapaDeCalorFantasma(Nodo[,] cuadricula, Nodo nodoFantasma)
    {
        distanciaAlFantasma.Clear();
        foreach (Nodo n in cuadricula)
        {
            if (n != null)
            {
                n.peligroFantasma = 0f;
                n.visitado = false;
            }
        }

        if (nodoFantasma == null) return;

        Queue<(Nodo nodo, int dist)> cola = new Queue<(Nodo, int)>();
        cola.Enqueue((nodoFantasma, 0));
        nodoFantasma.visitado = true;
        distanciaAlFantasma[nodoFantasma] = 0;

        while (cola.Count > 0)
        {
            var actual = cola.Dequeue();
            if (actual.dist == 0) actual.nodo.peligroFantasma = 800f;
            else if (actual.dist == 1) actual.nodo.peligroFantasma = 350f;
            else if (actual.dist == 2) actual.nodo.peligroFantasma = 150f;
            else if (actual.dist == 3) actual.nodo.peligroFantasma = 65f;
            else if (actual.dist == 4) actual.nodo.peligroFantasma = 25f;
            else if (actual.dist == 5) actual.nodo.peligroFantasma = 10f;

            foreach (Nodo vecino in actual.nodo.vecinos)
            {
                if (!vecino.visitado)
                {
                    vecino.visitado = true;
                    distanciaAlFantasma[vecino] = actual.dist + 1;
                    cola.Enqueue((vecino, actual.dist + 1));
                }
            }
        }
    }

    private int EjecutarDijkstraCompleto(Nodo[,] cuadricula, Nodo inicio)
    {
        foreach (Nodo n in cuadricula)
        {
            if (n != null)
            {
                n.costoAcumulado = float.MaxValue;
                n.nodoPadre = null;
                n.visitado = false;
            }
        }

        Nodo nodoAnterior = null;
        if (pilaHistorialPasos.Count >= 2)
        {
            Nodo actualTope = pilaHistorialPasos.Pop();
            nodoAnterior = pilaHistorialPasos.Peek();
            pilaHistorialPasos.Push(actualTope);
        }

        inicio.costoAcumulado = 0f;
        ColaPrioridad colaPrioridad = new ColaPrioridad();
        colaPrioridad.Encolar(inicio);
        int evaluados = 0;

        while (colaPrioridad.Cantidad > 0)
        {
            Nodo actual = colaPrioridad.Desencolar();
            if (actual.visitado) continue;
            actual.visitado = true;
            evaluados++;

            foreach (Nodo vecino in actual.vecinos)
            {
                if (vecino.visitado) continue;

                int distFantasma = distanciaAlFantasma.TryGetValue(vecino, out int df) ? df : 99;

                // Si es un callejón sin salida y el fantasma está a <= 9 pasos, penalizar fuertemente para no encerrarse
                float penalizacionTrampa = 0f;
                if (nodosCallejon.Contains(vecino) && !nodosCallejon.Contains(inicio))
                {
                    penalizacionTrampa = (distFantasma <= 9) ? 180f : 3.5f;
                }

                float bonoMoneda = (vecino.monedaObj != null) ? -0.45f : 0f;
                float penalizacionRetroceso = (actual == inicio && vecino == nodoAnterior) ? 1.8f : 0f;
                float pesoArista = Mathf.Max(0.2f, 1.0f + bonoMoneda + penalizacionRetroceso + penalizacionTrampa + vecino.peligroFantasma);

                float nuevoCosto = actual.costoAcumulado + pesoArista;
                if (nuevoCosto < vecino.costoAcumulado)
                {
                    vecino.costoAcumulado = nuevoCosto;
                    vecino.nodoPadre = actual;
                    colaPrioridad.Encolar(vecino);
                }
            }
        }

        return evaluados;
    }

    private void PintarMapaDeCalorEnPiso(Nodo[,] cuadricula)
    {
        if (cuadricula == null) return;
        foreach (Nodo n in cuadricula)
        {
            if (n != null && n.pisoRenderer != null)
            {
                if (n.peligroFantasma >= 350f)
                    n.pisoRenderer.material.color = new Color(1f, 0.12f, 0.12f);
                else if (n.peligroFantasma >= 150f)
                    n.pisoRenderer.material.color = new Color(1f, 0.45f, 0.1f);
                else if (n.peligroFantasma > 0f)
                    n.pisoRenderer.material.color = new Color(1f, 0.85f, 0.2f);
                else
                    n.pisoRenderer.material.color = n.colorPisoOriginal;
            }
        }
    }

    private void RestaurarColoresPiso(Nodo[,] cuadricula)
    {
        if (cuadricula == null) return;
        foreach (Nodo n in cuadricula)
        {
            if (n != null && n.pisoRenderer != null)
                n.pisoRenderer.material.color = n.colorPisoOriginal;
        }
    }

    private void ActualizarVisualNodosYRutas(Nodo[,] cuadricula, List<CandidatoRuta> candidatos)
    {
        LimpiarLineas();

        foreach (var par in visualesNodos)
        {
            Nodo n = par.Key;
            Renderer r = par.Value;
            if (r == null) continue;

            if (n.peligroFantasma > 0f)
            {
                r.material.color = new Color(1f, 0.2f, 0.2f, 0.95f);
                r.transform.localScale = Vector3.one * 0.55f;
            }
            else
            {
                r.material.color = new Color(0.25f, 0.75f, 1f, 0.6f);
                r.transform.localScale = Vector3.one * 0.40f;
            }
        }

        if (candidatos.Count == 0) return;

        // 1. Rutas descartadas (Naranja/Rojo)
        int lineaIdx = 0;
        for (int c = 1; c < candidatos.Count && lineaIdx < lineasCaminosDescartados.Count; c++)
        {
            List<Nodo> rutaAlt = candidatos[c].camino;
            if (rutaAlt.Count < 2) continue;
            if (candidatos[0].camino.Count > 1 && rutaAlt[1] == candidatos[0].camino[1]) continue;

            LineRenderer lr = lineasCaminosDescartados[lineaIdx];
            lr.positionCount = rutaAlt.Count;
            for (int i = 0; i < rutaAlt.Count; i++)
            {
                lr.SetPosition(i, rutaAlt[i].posicionMundo + new Vector3(0, ALTURA_LINEA, 0));
                if (visualesNodos.TryGetValue(rutaAlt[i], out Renderer rNodo))
                {
                    rNodo.material.color = new Color(1f, 0.45f, 0.1f, 1f);
                    rNodo.transform.localScale = Vector3.one * 0.60f;
                }
            }
            lineaIdx++;
        }

        // 2. Construir proyección extendida de la ruta óptima (mínimo 6 pasos visibles)
        List<Nodo> rutaVisualVerde = new List<Nodo>(candidatos[0].camino);
        HashSet<Nodo> yaEnRutaVerde = new HashSet<Nodo>(rutaVisualVerde);

        while (rutaVisualVerde.Count < 7)
        {
            Nodo punta = rutaVisualVerde[rutaVisualVerde.Count - 1];
            Nodo mejorSiguiente = null;
            float mejorPeso = float.MaxValue;

            foreach (Nodo v in punta.vecinos)
            {
                if (yaEnRutaVerde.Contains(v)) continue;
                int df = distanciaAlFantasma.TryGetValue(v, out int d) ? d : 99;
                float peso = v.peligroFantasma + (nodosCallejon.Contains(v) && df <= 9 ? 180f : 0f) + (v.monedaObj != null ? -0.5f : 1f);
                if (peso < mejorPeso)
                {
                    mejorPeso = peso;
                    mejorSiguiente = v;
                }
            }

            if (mejorSiguiente != null)
            {
                rutaVisualVerde.Add(mejorSiguiente);
                yaEnRutaVerde.Add(mejorSiguiente);
            }
            else break;
        }

        if (rutaVisualVerde.Count >= 2)
        {
            lineaRutaOptima.positionCount = rutaVisualVerde.Count;
            for (int i = 0; i < rutaVisualVerde.Count; i++)
            {
                lineaRutaOptima.SetPosition(i, rutaVisualVerde[i].posicionMundo + new Vector3(0, ALTURA_LINEA + 0.12f, 0));
                if (visualesNodos.TryGetValue(rutaVisualVerde[i], out Renderer rNodo))
                {
                    rNodo.material.color = new Color(0.1f, 1f, 0.35f, 1f);
                    rNodo.transform.localScale = Vector3.one * 0.78f;
                }
            }
        }
    }

    private void LimpiarLineas()
    {
        if (lineaRutaOptima != null) lineaRutaOptima.positionCount = 0;
        foreach (var lr in lineasCaminosDescartados)
            if (lr != null) lr.positionCount = 0;
    }

    public void LimpiarVisual()
    {
        LimpiarLineas();
        if (contenedorVisualGrafo != null)
            Destroy(contenedorVisualGrafo);
        visualesNodos.Clear();
        redGrafoConstruida = false;
        RestaurarColoresPiso(ultimaCuadricula);
    }

    void OnGUI()
    {
        if (!modoProfesorActivo) return;

        GUIStyle estiloCaja = new GUIStyle(GUI.skin.box);
        estiloCaja.alignment = TextAnchor.UpperLeft;
        estiloCaja.fontSize = 13;
        estiloCaja.richText = true;
        estiloCaja.normal.textColor = Color.white;

        string reporte =
            "<b>[ESTRUCTURA DE GRAFO EN VIVO - NODO + ARISTAS + DIJKSTRA]</b>  <i>(TAB: Ocultar)</i>\n" +
            "• Estado: <color=#00FF88><b>" + estadoActualIA + "</b></color>  |  Nodos evaluados: <b>" + nodosEvaluadosUltimoPaso + "</b> (" + tiempoCalculoMs.ToString("F3") + " ms)\n" +
            resumenComparacionCaminos +
            "• Nodos Azules = Grafo Base  |  Nodos Verdes = Ruta Elegida  |  Nodos Naranjas = Rutas Descartadas";

        GUI.Box(new Rect(15, 15, 650, 145), reporte, estiloCaja);
    }
}