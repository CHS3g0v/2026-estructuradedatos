using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrafoLaberinto : MonoBehaviour
{
    [Header("Modo de Control Principal")]
    [Tooltip("Activado = IA Maestra (Dijkstra). Desactivado = Control Manual (WASD / Flechas).")]
    public bool jugadorPrincipalEsIAMaestra = true;

    [Header("Modelos 3D")]
    public GameObject prefabPared;
    public GameObject prefabPiso;
    public GameObject prefabMoneda;
    public GameObject prefabJugadorBolita;
    public GameObject prefabPuertaSalida;
    public EnemigoBFS fantasmaBot;

    [Header("Podio y Sprites de Lugar (1ro al 6to)")]
    public Transform puntoCentroPodio;
    public Sprite[] spritesLugares;

    [Header("Configuración")]
    public float tamanoCasilla = 2f;
    public Nodo[,] cuadriculaNodos;
    public int monedasRestantes = 0;
    public bool minijuegoEnCurso = false;
    public Nodo nodoPuertaSalida = null;

    private GameObject[,] paredesEscenario;
    private int contadorEscapes = 0;

    private Color[] paletaBots = {
        new Color(0.1f, 0.85f, 1f),     // Cian
        new Color(1f, 0.25f, 0.25f),    // Rojo
        new Color(1f, 0.55f, 0.8f),     // Rosa
        new Color(1f, 0.6f, 0.1f),      // Naranja
        new Color(0.2f, 0.95f, 0.35f),  // Verde Neón
        new Color(0.7f, 0.3f, 1f)       // Morado
    };

    private Vector2Int[] puntosAparicion = {
        new Vector2Int(1, 1),
        new Vector2Int(1, 17),
        new Vector2Int(17, 1),
        new Vector2Int(17, 17),
        new Vector2Int(9, 1),
        new Vector2Int(9, 17)
    };

    public List<JugadorLaberinto> jugadoresEnMinijuego = new List<JugadorLaberinto>();
    private List<GameObject> objetosEscenario = new List<GameObject>();
    private List<GameObject> objetosPodio = new List<GameObject>();

    private int[,] mapaLaberinto = {
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
        {1,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,1},
        {1,0,1,1,0,1,1,1,0,1,0,1,1,1,0,1,1,0,1},
        {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
        {1,0,1,1,0,1,0,1,1,1,1,1,0,1,0,1,1,0,1},
        {1,0,0,0,0,1,0,0,0,1,0,0,0,1,0,0,0,0,1},
        {1,1,1,1,0,1,1,1,0,1,0,1,1,1,0,1,1,1,1},
        {1,0,0,0,0,1,0,0,0,0,0,0,0,1,0,0,0,0,1},
        {1,0,1,1,0,1,0,1,1,0,1,1,0,1,0,1,1,0,1},
        {1,0,0,0,0,0,0,1,0,0,0,1,0,0,0,0,0,0,1},
        {1,0,1,1,0,1,0,1,1,1,1,1,0,1,0,1,1,0,1},
        {1,0,0,0,0,1,0,0,0,0,0,0,0,1,0,0,0,0,1},
        {1,1,1,1,0,1,0,1,1,1,1,1,0,1,0,1,1,1,1},
        {1,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,1},
        {1,0,1,1,0,1,1,1,0,1,0,1,1,1,0,1,1,0,1},
        {1,0,0,1,0,0,0,0,0,0,0,0,0,0,0,1,0,0,1},
        {1,1,0,1,0,1,0,1,1,1,1,1,0,1,0,1,0,1,1},
        {1,0,0,0,0,1,0,0,0,1,0,0,0,1,0,0,0,0,1},
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
    };

    private int filas, columnas;

    void Awake()
    {
        filas = mapaLaberinto.GetLength(0);
        columnas = mapaLaberinto.GetLength(1);
    }

    void Update()
    {
        if (!minijuegoEnCurso) return;

        if (monedasRestantes <= 0 && nodoPuertaSalida == null)
        {
            AbrirPuertaSalidaAleatoria();
        }

        int activosEnLaberinto = 0;
        foreach (var j in jugadoresEnMinijuego)
        {
            if (j != null && !j.estaEliminado && !j.yaEscapo)
                activosEnLaberinto++;
        }

        if (activosEnLaberinto == 0)
        {
            minijuegoEnCurso = false;
            if (fantasmaBot != null) fantasmaBot.DetenerFantasma();
            Debug.Log("======================================================");
            Debug.Log("[GRAFO] Fase de Escape finalizada. Construyendo Árbol Binario de Búsqueda (BST) para el Podio...");
            Debug.Log("======================================================");
        }
    }

    private void AplicarColorModelo(GameObject objeto, Color color)
    {
        Renderer[] renderers = objeto.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            r.material.color = color;
        }
    }

    public void PrepararMinijuego(List<int> idsFigurasEnPartida, List<bool> esIAJugadores)
    {
        LimpiarTodo();
        CrearGrafoYModelos();

        List<Nodo> nodosLibres = new List<Nodo>();
        foreach (Nodo n in cuadriculaNodos)
        {
            if (n != null && !(n.gridX == 9 && n.gridY == 9))
                nodosLibres.Add(n);
        }

        List<Color> coloresAleatoriosBots = new List<Color>(paletaBots);
        for (int k = 0; k < coloresAleatoriosBots.Count; k++)
        {
            Color temp = coloresAleatoriosBots[k];
            int rand = Random.Range(k, coloresAleatoriosBots.Count);
            coloresAleatoriosBots[k] = coloresAleatoriosBots[rand];
            coloresAleatoriosBots[rand] = temp;
        }

        int total = Mathf.Clamp(idsFigurasEnPartida.Count, 1, 6);
        int indiceColorBot = 0;

        for (int i = 0; i < total; i++)
        {
            Vector2Int coord = puntosAparicion[i];
            Nodo nodoSpawn = cuadriculaNodos[coord.x, coord.y];

            if (nodoSpawn == null)
                nodoSpawn = nodosLibres[(i * (nodosLibres.Count / total)) % nodosLibres.Count];

            GameObject pacmanObj = Instantiate(prefabJugadorBolita, nodoSpawn.posicionMundo + new Vector3(0, 1f, 0), Quaternion.identity, transform);

            Color colorAsignado;
            string etiquetaNombre;

            if (!esIAJugadores[i])
            {
                colorAsignado = new Color(1f, 0.92f, 0.016f); // Amarillo Pac-Man clásico
                etiquetaNombre = "Pac-Man Amarillo (Tú)";
            }
            else
            {
                colorAsignado = coloresAleatoriosBots[indiceColorBot % coloresAleatoriosBots.Count];
                etiquetaNombre = "Bot #" + (indiceColorBot + 1);
                indiceColorBot++;
            }

            pacmanObj.name = etiquetaNombre;
            AplicarColorModelo(pacmanObj, colorAsignado);

            JugadorLaberinto ctrl = pacmanObj.GetComponent<JugadorLaberinto>();
            if (ctrl == null) ctrl = pacmanObj.AddComponent<JugadorLaberinto>();

            JugadorLaberinto.ModoControl modoAsignado = !esIAJugadores[i]
                ? (jugadorPrincipalEsIAMaestra ? JugadorLaberinto.ModoControl.IA_Maestra_Dijkstra : JugadorLaberinto.ModoControl.Humano)
                : JugadorLaberinto.ModoControl.BotBasico_BFS;

            ctrl.colorAsignado = colorAsignado;
            ctrl.Configurar(this, nodoSpawn, modoAsignado, etiquetaNombre);
            jugadoresEnMinijuego.Add(ctrl);
        }

        minijuegoEnCurso = false;
        if (fantasmaBot != null)
        {
            fantasmaBot.grafo = this;
            Nodo nodoCentro = cuadriculaNodos[9, 9];
            if (nodoCentro != null)
                fantasmaBot.transform.position = nodoCentro.posicionMundo + new Vector3(0, 1f, 0);
            fantasmaBot.gameObject.SetActive(true);
        }
    }

    public void ArrancarAccionMinijuego()
    {
        minijuegoEnCurso = true;
        if (fantasmaBot != null) fantasmaBot.ActivarFantasma();
        Debug.Log("[GRAFO] ¡Minijuego iniciado! Grafo de " + filas + "x" + columnas + " activo con " + monedasRestantes + " monedas.");
    }

    void CrearGrafoYModelos()
    {
        cuadriculaNodos = new Nodo[filas, columnas];
        paredesEscenario = new GameObject[filas, columnas];
        monedasRestantes = 0;
        nodoPuertaSalida = null;
        contadorEscapes = 0;

        for (int x = 0; x < filas; x++)
        {
            for (int y = 0; y < columnas; y++)
            {
                Vector3 posMundo = transform.position + new Vector3(x * tamanoCasilla, 0, y * tamanoCasilla);

                Renderer rendPiso = null;
                if (prefabPiso != null)
                {
                    GameObject piso = Instantiate(prefabPiso, posMundo, Quaternion.identity, transform);
                    objetosEscenario.Add(piso);
                    rendPiso = piso.GetComponent<Renderer>();
                }

                if (mapaLaberinto[x, y] == 0)
                {
                    Nodo nuevoNodo = new Nodo(x, y, posMundo);
                    if (rendPiso != null)
                    {
                        nuevoNodo.pisoRenderer = rendPiso;
                        nuevoNodo.colorPisoOriginal = rendPiso.material.color;
                    }
                    cuadriculaNodos[x, y] = nuevoNodo;

                    if (prefabMoneda != null && !(x == 9 && y == 9))
                    {
                        Vector3 posMoneda = posMundo + new Vector3(0, 1.0f, 0);
                        GameObject m = Instantiate(prefabMoneda, posMoneda, Quaternion.identity, transform);
                        nuevoNodo.monedaObj = m;
                        objetosEscenario.Add(m);
                        monedasRestantes++;
                    }
                }
                else if (mapaLaberinto[x, y] == 1)
                {
                    if (prefabPared != null)
                    {
                        Vector3 posPared = posMundo + new Vector3(0, 1f, 0);
                        GameObject p = Instantiate(prefabPared, posPared, Quaternion.identity, transform);
                        paredesEscenario[x, y] = p;
                        objetosEscenario.Add(p);
                    }
                }
            }
        }

        for (int x = 0; x < filas; x++)
        {
            for (int y = 0; y < columnas; y++)
            {
                if (cuadriculaNodos[x, y] != null)
                {
                    if (x > 0 && cuadriculaNodos[x - 1, y] != null) cuadriculaNodos[x, y].vecinos.Add(cuadriculaNodos[x - 1, y]);
                    if (x < filas - 1 && cuadriculaNodos[x + 1, y] != null) cuadriculaNodos[x, y].vecinos.Add(cuadriculaNodos[x + 1, y]);
                    if (y > 0 && cuadriculaNodos[x, y - 1] != null) cuadriculaNodos[x, y].vecinos.Add(cuadriculaNodos[x, y - 1]);
                    if (y < columnas - 1 && cuadriculaNodos[x, y + 1] != null) cuadriculaNodos[x, y].vecinos.Add(cuadriculaNodos[x, y + 1]);
                }
            }
        }
    }

    void AbrirPuertaSalidaAleatoria()
    {
        List<Vector2Int> candidatasBorde = new List<Vector2Int>();

        for (int x = 1; x < filas - 1; x++)
        {
            if (cuadriculaNodos[x, 1] != null) candidatasBorde.Add(new Vector2Int(x, 0));
            if (cuadriculaNodos[x, columnas - 2] != null) candidatasBorde.Add(new Vector2Int(x, columnas - 1));
        }
        for (int y = 1; y < columnas - 1; y++)
        {
            if (cuadriculaNodos[1, y] != null) candidatasBorde.Add(new Vector2Int(0, y));
            if (cuadriculaNodos[filas - 2, y] != null) candidatasBorde.Add(new Vector2Int(filas - 1, y));
        }

        if (candidatasBorde.Count == 0) return;

        Vector2Int elegida = candidatasBorde[Random.Range(0, candidatasBorde.Count)];

        if (paredesEscenario[elegida.x, elegida.y] != null)
        {
            Destroy(paredesEscenario[elegida.x, elegida.y]);
            paredesEscenario[elegida.x, elegida.y] = null;
        }

        Vector3 posPuerta = transform.position + new Vector3(elegida.x * tamanoCasilla, 0, elegida.y * tamanoCasilla);
        Nodo nuevoNodoSalida = new Nodo(elegida.x, elegida.y, posPuerta);
        nuevoNodoSalida.esPuertaSalida = true;
        cuadriculaNodos[elegida.x, elegida.y] = nuevoNodoSalida;
        nodoPuertaSalida = nuevoNodoSalida;

        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };
        for (int i = 0; i < 4; i++)
        {
            int nx = elegida.x + dx[i];
            int ny = elegida.y + dy[i];
            if (nx >= 0 && nx < filas && ny >= 0 && ny < columnas && cuadriculaNodos[nx, ny] != null)
            {
                nuevoNodoSalida.vecinos.Add(cuadriculaNodos[nx, ny]);
                cuadriculaNodos[nx, ny].vecinos.Add(nuevoNodoSalida);
            }
        }

        if (prefabPuertaSalida != null)
        {
            objetosEscenario.Add(Instantiate(prefabPuertaSalida, posPuerta + new Vector3(0, 1f, 0), Quaternion.identity, transform));
        }
        else
        {
            GameObject portal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            portal.transform.SetParent(transform);
            portal.transform.position = posPuerta + new Vector3(0, 1.2f, 0);
            portal.transform.localScale = new Vector3(1.5f, 1.2f, 1.5f);
            Destroy(portal.GetComponent<Collider>());
            portal.GetComponent<Renderer>().material.color = Color.green;
            objetosEscenario.Add(portal);
        }

        Debug.Log("[GRAFO DINÁMICO] ¡Se insertó nuevo Nodo de Escape en (" + elegida.x + ", " + elegida.y + ") y se enlazaron sus aristas en tiempo real!");
    }

    public int RegistrarEscape(JugadorLaberinto jugador)
    {
        contadorEscapes++;
        return contadorEscapes;
    }

    public Nodo ObtenerNodoMasCercanoAFantasma()
    {
        if (fantasmaBot == null || cuadriculaNodos == null) return null;

        Nodo masCercano = null;
        float distMin = float.MaxValue;
        Vector3 posF = fantasmaBot.transform.position;

        foreach (Nodo n in cuadriculaNodos)
        {
            if (n != null)
            {
                float d = Vector3.SqrMagnitude(n.posicionMundo - posF);
                if (d < distMin)
                {
                    distMin = d;
                    masCercano = n;
                }
            }
        }
        return masCercano;
    }

    public IEnumerator MostrarPodioConRuleta(Transform camaraTransform)
    {
        ArbolPodio arbol = new ArbolPodio();
        foreach (var j in jugadoresEnMinijuego)
        {
            arbol.Insertar(j);
        }

        List<JugadorLaberinto> ranking = arbol.ObtenerRankingOrdenado();
        int totalJugadores = ranking.Count;

        int[] indicesSpriteFinal = new int[totalJugadores];
        int lugarActual = 0;
        indicesSpriteFinal[0] = 0;

        for (int i = 1; i < totalJugadores; i++)
        {
            bool empatados = (ranking[i].yaEscapo == ranking[i - 1].yaEscapo) &&
                             (ranking[i].ordenEscape == ranking[i - 1].ordenEscape) &&
                             (ranking[i].monedasRecolectadas == ranking[i - 1].monedasRecolectadas);

            if (!empatados)
            {
                lugarActual++;
            }
            indicesSpriteFinal[i] = Mathf.Clamp(lugarActual, 0, Mathf.Max(0, spritesLugares.Length - 1));
        }

        Vector3 centro = puntoCentroPodio != null ? puntoCentroPodio.position : transform.position + new Vector3(18f, 20f, 18f);
        float separacion = 2.5f;
        float inicioX = -((totalJugadores - 1) * separacion) / 2f;

        List<SpriteRenderer> marcadoresCabeza = new List<SpriteRenderer>();

        for (int i = 0; i < totalJugadores; i++)
        {
            Vector3 posBolita = centro + new Vector3(inicioX + (i * separacion), 0, 0);
            GameObject modeloPodio = Instantiate(prefabJugadorBolita, posBolita, Quaternion.identity);
            AplicarColorModelo(modeloPodio, ranking[i].colorAsignado);
            objetosPodio.Add(modeloPodio);

            GameObject objSprite = new GameObject("LugarSprite_" + i);
            objSprite.transform.SetParent(modeloPodio.transform);
            objSprite.transform.localPosition = new Vector3(0, 1.8f, 0);
            objSprite.transform.localScale = Vector3.one * 0.4f;

            SpriteRenderer sr = objSprite.AddComponent<SpriteRenderer>();
            marcadoresCabeza.Add(sr);
        }

        float tiempoRuleta = 0f;
        int maxOpcionesRuleta = Mathf.Min(totalJugadores, spritesLugares.Length);

        while (tiempoRuleta < 2.2f)
        {
            for (int i = 0; i < totalJugadores; i++)
            {
                if (maxOpcionesRuleta > 0)
                {
                    int randomSprite = Random.Range(0, maxOpcionesRuleta);
                    marcadoresCabeza[i].sprite = spritesLugares[randomSprite];
                }
                if (camaraTransform != null)
                    marcadoresCabeza[i].transform.LookAt(camaraTransform);
            }
            tiempoRuleta += 0.08f;
            yield return new WaitForSeconds(0.08f);
        }

        Debug.Log("================ RESULTADOS FINALES (ÁRBOL BST IN-ORDER) ================");
        for (int i = 0; i < totalJugadores; i++)
        {
            if (spritesLugares.Length > 0)
                marcadoresCabeza[i].sprite = spritesLugares[indicesSpriteFinal[i]];

            string tipoIA = ranking[i].modoControl.ToString();
            string estado = ranking[i].yaEscapo ? ("ESCAPÓ (" + ranking[i].ordenEscape + "° lugar)") : "ATRAPADO POR FANTASMA";

            Debug.Log((indicesSpriteFinal[i] + 1) + "° Lugar | " + ranking[i].colorNombre +
                      " [" + tipoIA + "] -> " + estado + " | Monedas: " + ranking[i].monedasRecolectadas);

            CerebroIAAvanzada cerebro = ranking[i].GetComponent<CerebroIAAvanzada>();
            if (cerebro != null)
            {
                Debug.Log("   >>> [RENDIMIENTO IA MAESTRA] Decisiones: " + cerebro.totalDecisionesTomadas +
                          " | Nodos evaluados en Min-Heap: " + cerebro.totalNodosAnalizadosPartida +
                          " | Tiempo total CPU: " + cerebro.tiempoTotalCalculoMs.ToString("F2") + " ms");
            }
        }
        Debug.Log("=========================================================================");

        yield return new WaitForSeconds(3.5f);
    }

    public void LimpiarTodo()
    {
        foreach (var j in jugadoresEnMinijuego) if (j != null) Destroy(j.gameObject);
        jugadoresEnMinijuego.Clear();

        foreach (var obj in objetosEscenario) if (obj != null) Destroy(obj);
        objetosEscenario.Clear();

        foreach (var p in objetosPodio) if (p != null) Destroy(p.gameObject);
        objetosPodio.Clear();

        nodoPuertaSalida = null;
    }

    public Nodo EncontrarMonedaMasCercana(Nodo inicio)
    {
        if (inicio == null) return null;
        Queue<Nodo> frontera = new Queue<Nodo>();
        frontera.Enqueue(inicio);

        foreach (Nodo n in cuadriculaNodos)
            if (n != null) { n.visitado = false; n.nodoPadre = null; }
        inicio.visitado = true;

        while (frontera.Count > 0)
        {
            Nodo actual = frontera.Dequeue();
            if (actual.monedaObj != null) return actual;

            foreach (Nodo vecino in actual.vecinos)
            {
                if (!vecino.visitado)
                {
                    vecino.visitado = true;
                    vecino.nodoPadre = actual;
                    frontera.Enqueue(vecino);
                }
            }
        }
        return null;
    }

    public List<Nodo> EncontrarRutaBFS(Nodo inicio, Nodo meta)
    {
        if (inicio == null || meta == null) return null;
        Queue<Nodo> frontera = new Queue<Nodo>();
        frontera.Enqueue(inicio);

        foreach (Nodo n in cuadriculaNodos)
            if (n != null) { n.visitado = false; n.nodoPadre = null; }
        inicio.visitado = true;

        while (frontera.Count > 0)
        {
            Nodo actual = frontera.Dequeue();
            if (actual == meta) break;

            foreach (Nodo vecino in actual.vecinos)
            {
                if (!vecino.visitado)
                {
                    vecino.visitado = true;
                    vecino.nodoPadre = actual;
                    frontera.Enqueue(vecino);
                }
            }
        }

        List<Nodo> rutaFinal = new List<Nodo>();
        Nodo rastreo = meta;
        while (rastreo != null)
        {
            rutaFinal.Add(rastreo);
            rastreo = rastreo.nodoPadre;
        }
        rutaFinal.Reverse();
        return rutaFinal;
    }
}