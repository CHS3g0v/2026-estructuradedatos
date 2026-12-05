using System.Collections.Generic;
using UnityEngine;

public class EnemigoBFS : MonoBehaviour
{
    public GrafoLaberinto grafo;
    public float velocidad = 6.8f;
    private bool activo = false;
    private Nodo nodoActual;
    private Nodo nodoDestino;

    public void ActivarFantasma()
    {
        if (grafo == null) grafo = FindFirstObjectByType<GrafoLaberinto>();
        nodoActual = grafo.ObtenerNodoMasCercanoAFantasma();
        nodoDestino = nodoActual;
        activo = true;
    }

    public void DetenerFantasma()
    {
        activo = false;
    }

    void Update()
    {
        if (!activo || grafo == null || !grafo.minijuegoEnCurso || nodoDestino == null) return;

        Vector3 objetivoPos = nodoDestino.posicionMundo + new Vector3(0, 1f, 0);
        Vector3 direccion = objetivoPos - transform.position;
        direccion.y = 0f;
        if (direccion.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direccion), 12f * Time.deltaTime);
        }

        transform.position = Vector3.MoveTowards(transform.position, objetivoPos, velocidad * Time.deltaTime);

        // Capturar jugadores al contacto
        foreach (var j in grafo.jugadoresEnMinijuego)
        {
            if (j != null && !j.estaEliminado && !j.yaEscapo)
            {
                if (Vector3.Distance(transform.position, j.transform.position) < 1.15f)
                {
                    j.SerAtrapado();
                }
            }
        }

        if (Vector3.Distance(transform.position, objetivoPos) < 0.05f)
        {
            nodoActual = nodoDestino;
            ElegirSiguientePasoTactico();
        }
    }

    void ElegirSiguientePasoTactico()
    {
        JugadorLaberinto objetivoPrioritario = null;
        float mejorPuntajeCaza = float.MaxValue;

        foreach (var j in grafo.jugadoresEnMinijuego)
        {
            if (j == null || j.estaEliminado || j.yaEscapo || j.nodoActual == null) continue;

            float distReal = Vector3.Distance(transform.position, j.transform.position);

            // Prioriza presas cercanas y también presiona un poco más al líder en monedas
            float puntaje = distReal - (j.monedasRecolectadas * 0.15f);
            if (puntaje < mejorPuntajeCaza)
            {
                mejorPuntajeCaza = puntaje;
                objetivoPrioritario = j;
            }
        }

        if (objetivoPrioritario == null) return;

        // 1. Si ya está muy cerca (menos de 4 casillas), persecución directa a matar
        float distanciaAPresa = Vector3.Distance(nodoActual.posicionMundo, objetivoPrioritario.nodoActual.posicionMundo);
        Nodo nodoEmboscada = objetivoPrioritario.nodoActual;

        // 2. Si está a media distancia, predice 2 nodos adelante de su dirección para cortarle el paso
        if (distanciaAPresa > grafo.tamanoCasilla * 3.5f && objetivoPrioritario.nodoDestino != null)
        {
            Nodo predicho = PredecirNodoAdelante(objetivoPrioritario.nodoActual, objetivoPrioritario.nodoDestino, 2);
            if (predicho != null) nodoEmboscada = predicho;
        }

        // 3. Si la puerta de salida ya está abierta y un jugador va hacia ella, interceptar hacia la salida
        if (grafo.nodoPuertaSalida != null && distanciaAPresa > grafo.tamanoCasilla * 4f)
        {
            List<Nodo> rutaCorteSalida = grafo.EncontrarRutaBFS(nodoActual, grafo.nodoPuertaSalida);
            if (rutaCorteSalida != null && rutaCorteSalida.Count > 1)
            {
                nodoDestino = rutaCorteSalida[1];
                return;
            }
        }

        List<Nodo> rutaCaza = grafo.EncontrarRutaBFS(nodoActual, nodoEmboscada);
        if (rutaCaza != null && rutaCaza.Count > 1)
        {
            nodoDestino = rutaCaza[1];
        }
        else
        {
            List<Nodo> rutaDirecta = grafo.EncontrarRutaBFS(nodoActual, objetivoPrioritario.nodoActual);
            if (rutaDirecta != null && rutaDirecta.Count > 1)
                nodoDestino = rutaDirecta[1];
        }
    }

    private Nodo PredecirNodoAdelante(Nodo actual, Nodo siguiente, int pasos)
    {
        int dx = siguiente.gridX - actual.gridX;
        int dy = siguiente.gridY - actual.gridY;
        Nodo cursor = siguiente;

        for (int i = 0; i < pasos; i++)
        {
            Nodo continuacion = null;
            foreach (Nodo v in cursor.vecinos)
            {
                if (v.gridX == cursor.gridX + dx && v.gridY == cursor.gridY + dy)
                {
                    continuacion = v;
                    break;
                }
            }
            if (continuacion != null)
                cursor = continuacion;
            else
                break;
        }
        return cursor;
    }
}