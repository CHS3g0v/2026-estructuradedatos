





using System;

namespace Tarea6_2_MetodosBusqueda
{
    internal static class GestorClaves
    {
        public static int SolicitarCantidad()
        {
            int cantidad = 0;

            do
            {
                Console.Write("\nIngresa cantidad de folios unicos (entre 10 y 500): ");
                if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad >= 10 && cantidad <= 500)
                {
                    Console.WriteLine($"Cantidad actualizada a {cantidad} folios.\n");
                    return cantidad;
                }

                Console.WriteLine("Ingresa un entero entre 10 y 500.");
            } while (true);
        }

        public static int[] GenerarClavesUnicas(int n, int semilla)
        {
            Random rand = new Random(semilla);
            int[] claves = new int[n];
            int totalActual = 0;

            while (totalActual < n)
            {
                // Folios simulados entre 1000 y 9999
                int candidato = rand.Next(1000, 10000);
                bool repetida = false;

                for (int i = 0; i < totalActual; i++)
                {
                    if (claves[i] == candidato)
                    {
                        repetida = true;
                        break;
                    }
                }

                if (!repetida)
                {
                    claves[totalActual] = candidato;
                    totalActual++;
                }
            }

            return claves;
        }

        public static int[] ObtenerCopiaOrdenada(int[] originales)
        {
            int[] copia = (int[])originales.Clone();
            Array.Sort(copia);
            return copia;
        }

        // Busca dos claves distintas que caigan en la misma cubeta (mismo residuo % tamTabla)
        public static bool BuscarParEnColision(int[] claves, int tamTabla, out int claveA, out int claveB, out int indiceHash)
        {
            for (int i = 0; i < claves.Length; i++)
            {
                for (int j = i + 1; j < claves.Length; j++)
                {
                    int h1 = claves[i] % tamTabla;
                    int h2 = claves[j] % tamTabla;
                    if (h1 == h2)
                    {
                        claveA = claves[i];
                        claveB = claves[j];
                        indiceHash = h1;
                        return true;
                    }
                }
            }

            claveA = 0;
            claveB = 0;
            indiceHash = 0;
            return false;
        }

        // Genera una clave que NO exista en el arreglo
        public static int GenerarClaveAusente(int[] claves)
        {
            int candidata = 99999;
            bool existe = true;

            while (existe)
            {
                existe = false;
                for (int i = 0; i < claves.Length; i++)
                {
                    if (claves[i] == candidata)
                    {
                        existe = true;
                        candidata++;
                        break;
                    }
                }
            }

            return candidata;
        }
    }
}

