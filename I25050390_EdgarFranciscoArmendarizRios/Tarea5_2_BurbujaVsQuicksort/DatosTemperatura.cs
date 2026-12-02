using System;

namespace Tarea5_2_BurbujaVsQuicksort
{
    internal static class DatosTemperatura 
    {
        public static int SolicitarCantidad()
        {
            int cantidad = 0;
            bool valido = false;

            do
            {
                Console.Write("\nIngresa la cantidad de mediciones de temperatura (minimo 10): ");
                if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad >= 10)
                {
                    valido = true;
                }
                else
                {
                    Console.WriteLine("Valor no valido. Escribe un entero mayor o igual a 10.");
                }
            } while (!valido);

            Console.WriteLine($"Cantidad actualizada a {cantidad} mediciones.\n");
            return cantidad;
        }

        public static double[] GenerarAleatorios(int n, double minCelsius, double maxCelsius, int semilla)
        {
            Random random = new Random(semilla); // semilla fija para repetir las mismas pruebas cada vez que corro
            double[] lecturas = new double[n]; // arreglo de doubles (decimales) de tamano n

            for (int i = 0; i < n; i++)
            {
                // NextDouble da entre 0.0 y 1.0; con esto lo escalo al rango de minCelsius a maxCelsius
                double temp = minCelsius + random.NextDouble() * (maxCelsius - minCelsius);
                lecturas[i] = Math.Round(temp, 2); // redondeo a 2 decimales para que se vea limpio
            }

            return lecturas;
        }

        public static double[] ClonarAscendente(double[] origen)
        {
            double[] copia = (double[])origen.Clone(); // Clone() crea otro arreglo separado; el (double[]) convierte el tipo Object a double[]
            Array.Sort(copia); // ordena de menor a mayor en el mismo arreglo copia
            return copia;
        }

        public static double[] ClonarDescendente(double[] origenAscendente)
        {
            double[] copia = (double[])origenAscendente.Clone(); // parto del ascendente para no volver a ordenar
            Array.Reverse(copia); // invierte el orden y queda de mayor a menor
            return copia;
        }
    }
}