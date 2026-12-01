using System;
using System.Collections.Generic;

class Grafo
{
    // Nodo -> (vecino -> peso del tramo).
    private readonly Dictionary<string, Dictionary<string, int>> adyacencias =
        new Dictionary<string, Dictionary<string, int>>();

    public void AgregarNodo(string nodo)
    {
        if (!adyacencias.ContainsKey(nodo))
        {
            adyacencias[nodo] = new Dictionary<string, int>();
        }
    }

    public void AgregarArista(string origen, string destino, int peso)
    {
        if (!adyacencias.ContainsKey(origen) || !adyacencias.ContainsKey(destino))
        {
            throw new ArgumentException("Ambos nodos deben existir antes de agregar la arista.");
        }

        if (peso < 0)
        {
            throw new ArgumentException("Dijkstra requiere pesos de cero o más.");
        }

        // Registra el mismo peso en ambos sentidos.
        adyacencias[origen][destino] = peso;
        adyacencias[destino][origen] = peso;
    }

    public List<string> Dijkstra_Objetivo(string inicio, string objetivo, out long costoTotal)
    {
        costoTotal = 0;
        List<string> camino = new List<string>();

        if (!adyacencias.ContainsKey(inicio) || !adyacencias.ContainsKey(objetivo))
        {
            return camino;
        }

        Dictionary<string, long> distancias = new Dictionary<string, long>();
        Dictionary<string, string> anteriores = new Dictionary<string, string>();
        HashSet<string> visitados = new HashSet<string>();
        PriorityQueue<string, long> pendientes = new PriorityQueue<string, long>();

        foreach (string nodo in adyacencias.Keys)
        {
            distancias[nodo] = long.MaxValue; // Todavía no conocemos una ruta.
        }

        distancias[inicio] = 0;
        pendientes.Enqueue(inicio, 0);

        while (pendientes.Count > 0)
        {
            // La cola entrega el nodo pendiente con menor costo acumulado.
            string actual = pendientes.Dequeue();

            // Un mismo nodo pudo entrar de nuevo al mejorar su costo.
            if (visitados.Contains(actual))
            {
                continue;
            }

            visitados.Add(actual);
            Console.WriteLine($"Reviso {actual} con costo {distancias[actual]}");

            if (actual == objetivo)
            {
                costoTotal = distancias[objetivo];
                string nodo = objetivo;
                camino.Add(nodo);

                while (nodo != inicio)
                {
                    nodo = anteriores[nodo];
                    camino.Add(nodo);
                }

                camino.Reverse();
                return camino;
            }

            foreach (var tramo in adyacencias[actual])
            {
                string vecino = tramo.Key;
                int peso = tramo.Value;
                long nuevoCosto = distancias[actual] + peso;

                if (nuevoCosto < distancias[vecino])
                {
                    distancias[vecino] = nuevoCosto;
                    anteriores[vecino] = actual;
                    pendientes.Enqueue(vecino, nuevoCosto);
                    Console.WriteLine($"  Actualizo {vecino} a {nuevoCosto} pasando por {actual}");
                }
            }
        }

        return camino;
    }
}

class Program
{
    static void Main()
    {
        Grafo grafo = new Grafo();
        grafo.AgregarNodo("A");
        grafo.AgregarNodo("B");
        grafo.AgregarNodo("C");
        grafo.AgregarNodo("D");

        grafo.AgregarArista("A", "B", 2);
        grafo.AgregarArista("A", "C", 6);
        grafo.AgregarArista("B", "C", 1);
        grafo.AgregarArista("B", "D", 7);
        grafo.AgregarArista("C", "D", 2);

        List<string> camino = grafo.Dijkstra_Objetivo("A", "D", out long costoTotal);

        if (camino.Count > 0)
        {
            Console.WriteLine("\nRuta: " + string.Join(" -> ", camino));
            Console.WriteLine($"Costo total: {costoTotal} minutos");
        }
        else
        {
            Console.WriteLine("No hay una ruta entre esos nodos.");
        }
    }
}
