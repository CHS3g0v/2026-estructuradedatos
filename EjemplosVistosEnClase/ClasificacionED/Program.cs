using System;

namespace ClasificacionED
{
    class Program
    {
        static void Main(string[] args)
        {
            // Aquí puedes agregar cualquier lógica adicional que desees ejecutar al iniciar el programa.

            Console.WriteLine("Hello, World!");

            int variable1 = 10;

            List<EstructuraInfo> estructuras = new()
            {
                new("Arreglo", "Lineal", "Homogénea", "Estática", "Índice"),
                new("Lista", "Lineal", "Homogénea", "Dinámica", "Secuencia"),
                new("Pila", "Lineal", "Homogénea", "Dinámica", "LIFO"),
                new("Cola", "Lineal", "Homogénea", "Dinámica", "FIFO"),
                new("Árbol", "No lineal", "Homogénea", "Dinámica", "Jerarquía"),
                new("Grafo", "No lineal", "Homogénea", "Dinámica", "Red")
            };

            Console.WriteLine("CLASIFICACIÓN DE ESTRUCTURAS");
            foreach (EstructuraInfo e in estructuras)
            {
                Console.WriteLine($"{e.Nombre,-8} | {e.Organizacion,-9} | " +
                                $"{e.Composicion,-11} | {e.Tamano,-8} | {e.Regla}");
            }

            int[] vector = new int[5];
            vector[0] = 10;
            vector[1] = 20;
            vector[2] = 30;
            vector[3] = 40;
            vector[4] = 50;

            Console.WriteLine("Ingrese 5 números enteros:");
            for (int i = 0; i < vector.Length; i++)
            {
                vector[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Los números ingresados son:");
            for (int i = 0; i < vector.Length; i++)
            {
                Console.WriteLine(vector[i]);
            }

            int[,] vector2 = new int[3, 2];
            Console.WriteLine("Ingrese 6 números enteros para una matriz 3x2:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    vector2[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("Los números ingresados en la matriz son:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(vector2[i, j] + " ");
                }
                Console.WriteLine();
            }


        }
    }
}


// Definición de estructura de datos para almacenar información de una estructura



record EstructuraInfo(
    string Nombre,
    string Organizacion,
    string Composicion,
    string Tamano,
    string Regla
    );