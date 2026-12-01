using System;
using System.Collections.Generic;

// Grafo no dirigido, sin pesos, representado mediante listas de adyacencia.
class Grafo
{
    private Dictionary<string, List<string>> adyacencias = new Dictionary<string, List<string>>();

    public void AgregarNodo(string nodo)
    {
        if (!adyacencias.ContainsKey(nodo))
            adyacencias[nodo] = new List<string>();
    }

    public void AgregarArista(string origen, string destino)
    {
        if (!adyacencias.ContainsKey(origen) || !adyacencias.ContainsKey(destino))
        {
            throw new ArgumentException(
                "Ambos nodos deben existir antes de agregar la arista.");
        }

        // Evita conexiones duplicadas.
        if (!adyacencias[origen].Contains(destino))
            adyacencias[origen].Add(destino);

        if (!adyacencias[destino].Contains(origen))
            adyacencias[destino].Add(origen);
    }









    // Breadth-First Search (BFS): Busca en anchura, explora todos los vecinos de un nodo antes de pasar a los vecinos de esos vecinos.
    // BFS es útil para encontrar el camino más corto en un grafo no ponderado y para explorar todos los nodos a un nivel antes de profundizar.
    // Utiliza Queue (cola) para mantener el orden de exploración y un HashSet para rastrear los nodos visitados.
    // Complejidad temporal: O(V + E), donde V es el número de vértices (nodos) y E es el número de aristas (conexiones).
    // Utiliza el conceto FIFO (First In, First Out) para procesar los nodos en el orden en que fueron descubiertos.

    // Debe devolver todos los nodos alcanzables desde el nodo de inicio en el orden en que fueron visitados.

    public List<string> BFS(string inicio)
    {
        List<string> recorrido = new List<string>();

        if (!adyacencias.ContainsKey(inicio))
            return recorrido;

        Queue<string> cola = new Queue<string>();
        HashSet<string> visitados = new HashSet<string>();

        cola.Enqueue(inicio);
        visitados.Add(inicio);

        while (cola.Count > 0)
        {
            string nodo = cola.Dequeue();
            recorrido.Add(nodo);

            foreach (string vecino in adyacencias[nodo])
            {
                if (visitados.Add(vecino))
                    cola.Enqueue(vecino);
            }
        }

        return recorrido;
    }

    // BFS con objetivo: Busca en anchura hasta encontrar un nodo objetivo específico.
    // Debe devolver el camino más corto desde el nodo de inicio hasta el nodo objetivo si existe.

    public List<string> BFS_Objetivo(string inicio, string objetivo)
    {
        // No hay camino si alguno de los nodos no existe.
        if (!adyacencias.ContainsKey(inicio) || !adyacencias.ContainsKey(objetivo))
        {
            return new List<string>();
        }

        Queue<string> cola = new Queue<string>();
        HashSet<string> visitados = new HashSet<string>();

        // Guarda desde qué nodo se descubrió cada vecino.
        Dictionary<string, string> anteriores = new Dictionary<string, string>();

        cola.Enqueue(inicio);
        visitados.Add(inicio);

        while (cola.Count > 0)
        {
            string nodo = cola.Dequeue();

            if (nodo == objetivo)
            {
                List<string> camino = new List<string>();
                string actual = objetivo;

                // Reconstruye el camino desde el objetivo al inicio.
                camino.Add(actual);

                while (actual != inicio)
                {
                    actual = anteriores[actual];
                    camino.Add(actual);
                }

                camino.Reverse();
                return camino;
            }

            foreach (string vecino in adyacencias[nodo])
            {
                if (visitados.Add(vecino))
                {
                    anteriores[vecino] = nodo;
                    cola.Enqueue(vecino);
                }
            }
        }

        return new List<string>();
    }

    // Dijkstra: calcula las distancias mínimas desde el inicio.
    // En este grafo todas las aristas tienen costo 1.
    // Utiliza un SortedSet para procesar primero la menor distancia.
    // Devuelve las distancias; int.MaxValue indica un nodo inalcanzable.
    public Dictionary<string, int> Dijkstra(string inicio)
    {
        // Verifica que el nodo de inicio exista en el grafo.
        if (!adyacencias.ContainsKey(inicio))
        {
            throw new ArgumentException("El nodo de inicio no existe.");
        }

        // Inicializa las distancias a todos los nodos como infinito, excepto el nodo de inicio que es 0.
        Dictionary<string, int> distancias = new Dictionary<string, int>();
        foreach (var nodo in adyacencias.Keys)
        {
            distancias[nodo] = int.MaxValue;
        }
        distancias[inicio] = 0;

        // Cola de prioridad para explorar los nodos con la distancia más corta conocida primero.
        var colaPrioridad = new SortedSet<(int distancia, string nodo)>();
        colaPrioridad.Add((0, inicio));

        while (colaPrioridad.Count > 0)
        {
            var (distanciaActual, nodoActual) = colaPrioridad.Min;
            colaPrioridad.Remove(colaPrioridad.Min);

            foreach (var vecino in adyacencias[nodoActual])
            {
                // Asumimos que todas las aristas tienen un peso de 1 para este ejemplo.
                int nuevaDistancia = distanciaActual + 1;

                if (nuevaDistancia < distancias[vecino])
                {
                    distancias[vecino] = nuevaDistancia;
                    colaPrioridad.Add((nuevaDistancia, vecino));
                }
            }
        }

        return distancias;
    }

    public List<string> Dijkstra_Objetivo(string inicio, string objetivo)
    {
        if (!adyacencias.ContainsKey(inicio) || !adyacencias.ContainsKey(objetivo))
        {
            return new List<string>();
        }

        Dictionary<string, int> distancias = new Dictionary<string, int>();

        Dictionary<string, string> anteriores = new Dictionary<string, string>();

        foreach (string nodo in adyacencias.Keys)
            distancias[nodo] = int.MaxValue;

        distancias[inicio] = 0;

        var cola = new SortedSet<(int distancia, string nodo)>();
        cola.Add((0, inicio));

        while (cola.Count > 0)
        {
            var actual = cola.Min;
            cola.Remove(actual);

            int distanciaActual = actual.distancia;
            string nodoActual = actual.nodo;

            // Descarta una entrada si ya existe una distancia menor.
            if (distanciaActual > distancias[nodoActual])
                continue;

            if (nodoActual == objetivo)
            {
                List<string> camino = new List<string>();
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

            foreach (string vecino in adyacencias[nodoActual])
            {
                // En este grafo todas las conexiones cuestan 1.
                int nuevaDistancia = distanciaActual + 1;

                if (nuevaDistancia < distancias[vecino])
                {
                    distancias[vecino] = nuevaDistancia;
                    anteriores[vecino] = nodoActual;

                    cola.Add((nuevaDistancia, vecino));
                }
            }
        }

        return new List<string>();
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
        grafo.AgregarNodo("E");
        grafo.AgregarNodo("F");
        grafo.AgregarNodo("G");
        grafo.AgregarNodo("H");
        grafo.AgregarNodo("I");
        grafo.AgregarNodo("J");

        grafo.AgregarArista("A", "B");
        grafo.AgregarArista("A", "C");
        grafo.AgregarArista("C", "F");
        grafo.AgregarArista("B", "E");
        grafo.AgregarArista("E", "I");
        grafo.AgregarArista("F", "J");
        grafo.AgregarArista("I", "J");
        grafo.AgregarArista("A", "G");
        grafo.AgregarArista("G", "H");


       
        // Ejemplo de BFS
        Console.WriteLine("BFS desde A:");
        var recorridos = grafo.BFS("A");
        Console.WriteLine(string.Join(", ", recorridos));

        

        // Ejemplo de BFS con objetivo
        Console.WriteLine("\nBFS desde A buscando J:");
        var camino = grafo.BFS_Objetivo("A", "J");
        if (camino.Count > 0)
        {
            Console.WriteLine("Camino encontrado: " + string.Join(" -> ", camino));

            Console.WriteLine("Conexiones: " + (camino.Count - 1));
        }
        else
        {
            Console.WriteLine("No se encontró un camino hacia el objetivo.");
        }

        

        // Ejemplo de Dijkstra
        Console.WriteLine("\nDijkstra desde A:");
        var distancias = grafo.Dijkstra("A");
        foreach (var resultado in distancias)
        {
            string distancia = resultado.Value == int.MaxValue ? "Sin camino" : resultado.Value.ToString();

            Console.WriteLine($"Distancia a {resultado.Key}: {distancia}");
        }


        // Ejemplo de Dijkstra con objetivo
        Console.WriteLine("\nDijkstra desde A buscando J:");
        var caminoDijkstra = grafo.Dijkstra_Objetivo("A", "J");
        if (caminoDijkstra.Count > 0)
        {
            Console.WriteLine(
                "Camino: " + string.Join(" -> ", caminoDijkstra));

            Console.WriteLine(
                "Conexiones: " + (caminoDijkstra.Count - 1));
        }
        else
        {
            Console.WriteLine("No existe un camino.");
        }
      




    }
}