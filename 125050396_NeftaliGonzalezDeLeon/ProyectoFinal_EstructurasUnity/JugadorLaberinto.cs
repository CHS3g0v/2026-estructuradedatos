using System.Collections.Generic;
using UnityEngine;

public class JugadorLaberinto : MonoBehaviour
{
    public enum ModoControl
    {
        Humano,
        IA_Maestra_Dijkstra,
        BotBasico_BFS
    }

    public ModoControl modoControl;
    public string colorNombre;
    public Color colorAsignado;
    public int monedasRecolectadas = 0;
    public bool estaEliminado = false;
    public bool yaEscapo = false;
    public int ordenEscape = 999;

    public Nodo nodoActual;
    public Nodo nodoDestino;
    private GrafoLaberinto grafo;
    private CerebroIAAvanzada cerebroAvanzado;
    private float velocidad = 7.5f;

    public void Configurar(GrafoLaberinto grafoRef, Nodo inicio, ModoControl modo, string nombre)
    {
        grafo = grafoRef;
        nodoActual = inicio;
        nodoDestino = inicio;
        modoControl = modo;
        colorNombre = nombre;

        if (modoControl == ModoControl.IA_Maestra_Dijkstra)
        {
            cerebroAvanzado = gameObject.AddComponent<CerebroIAAvanzada>();
            velocidad = 8.2f;
        }
    }

    void Update()
    {
        if (grafo == null || !grafo.minijuegoEnCurso || estaEliminado || yaEscapo) return;

        Vector3 objetivoPos = nodoDestino.posicionMundo + new Vector3(0, 1f, 0);
        Vector3 direccion = objetivoPos - transform.position;
        direccion.y = 0f;

        if (direccion.sqrMagnitude > 0.001f)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, 15f * Time.deltaTime);
        }

        transform.position = Vector3.MoveTowards(transform.position, objetivoPos, velocidad * Time.deltaTime);

        if (Vector3.Distance(transform.position, objetivoPos) < 0.05f)
        {
            nodoActual = nodoDestino;
            RevisarCasillaActual();
            ElegirSiguientePaso();
        }
    }

    void RevisarCasillaActual()
    {
        if (nodoActual.monedaObj != null)
        {
            Destroy(nodoActual.monedaObj);
            nodoActual.monedaObj = null;
            monedasRecolectadas++;
            grafo.monedasRestantes--;
        }

        if (nodoActual.esPuertaSalida && !yaEscapo)
        {
            yaEscapo = true;
            ordenEscape = grafo.RegistrarEscape(this);
            if (cerebroAvanzado != null) cerebroAvanzado.LimpiarVisual();
            Debug.Log("[ESCAPE] " + colorNombre + " (" + modoControl + ") escapó en lugar #" + ordenEscape);
            gameObject.SetActive(false);
        }
    }

    void ElegirSiguientePaso()
    {
        if (yaEscapo || estaEliminado) return;

        if (modoControl == ModoControl.Humano)
        {
            int dx = 0, dy = 0;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) dy = 1;
            else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) dy = -1;
            else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) dx = 1;
            else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) dx = -1;

            if (dx != 0 || dy != 0)
            {
                foreach (Nodo v in nodoActual.vecinos)
                {
                    if (v.gridX == nodoActual.gridX + dx && v.gridY == nodoActual.gridY + dy)
                    {
                        nodoDestino = v;
                        return;
                    }
                }
            }
        }
        else if (modoControl == ModoControl.IA_Maestra_Dijkstra && cerebroAvanzado != null)
        {
            Nodo nodoFantasma = grafo.ObtenerNodoMasCercanoAFantasma();
            List<Nodo> ruta = cerebroAvanzado.ObtenerSiguienteRutaOptima(grafo.cuadriculaNodos, nodoActual, nodoFantasma, grafo.nodoPuertaSalida);
            if (ruta != null && ruta.Count > 1)
            {
                nodoDestino = ruta[1];
            }
            else if (nodoActual.vecinos.Count > 0)
            {
                nodoDestino = nodoActual.vecinos[Random.Range(0, nodoActual.vecinos.Count)];
            }
        }
        else if (modoControl == ModoControl.BotBasico_BFS)
        {
            Nodo meta = grafo.nodoPuertaSalida != null ? grafo.nodoPuertaSalida : grafo.EncontrarMonedaMasCercana(nodoActual);
            if (meta != null)
            {
                List<Nodo> ruta = grafo.EncontrarRutaBFS(nodoActual, meta);
                if (ruta != null && ruta.Count > 1)
                {
                    nodoDestino = ruta[1];
                    return;
                }
            }
            if (nodoActual.vecinos.Count > 0)
                nodoDestino = nodoActual.vecinos[Random.Range(0, nodoActual.vecinos.Count)];
        }
    }

    public void SerAtrapado()
    {
        if (estaEliminado || yaEscapo) return;
        estaEliminado = true;
        if (cerebroAvanzado != null) cerebroAvanzado.LimpiarVisual();
        Debug.Log("[ATRAPADO] " + colorNombre + " (" + modoControl + ") fue capturado con " + monedasRecolectadas + " monedas.");
        gameObject.SetActive(false);
    }
}