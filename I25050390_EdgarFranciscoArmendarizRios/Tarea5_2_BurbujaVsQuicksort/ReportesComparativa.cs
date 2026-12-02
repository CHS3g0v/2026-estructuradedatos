using System;
using System.Diagnostics; // necesario para usar Stopwatch

namespace Tarea5_2_BurbujaVsQuicksort
{
   
    internal struct ResultadoPrueba
    {
        public string OrdenInicial;
        public string Algoritmo;
        public long Comparaciones;
        public double TiempoMs;
        public bool OrdenCorrecto;
    }

    internal static class ReportesComparativa
    {
        public static void EjecutarComparativa(int totalDatos)
        {
            double[] aleatorio = DatosTemperatura.GenerarAleatorios(totalDatos, 5.0, 42.0, 2026);
            double[] ascendente = DatosTemperatura.ClonarAscendente(aleatorio);
            double[] descendente = DatosTemperatura.ClonarDescendente(ascendente);

            string[] nombresOrden = { "Aleatorio", "Ascendente", "Descendente" };
            double[][] lotes = { aleatorio, ascendente, descendente }; // arreglo de arreglos (jagged array)

            ResultadoPrueba[] resultados = new ResultadoPrueba[6]; // 3 ordenes x 2 algoritmos = 6 resultados
            int idx = 0;

            for (int i = 0; i < lotes.Length; i++)
            {
                // clono aparte para que cada algoritmo trabaje sobre los mismos datos sin pisarse
                double[] copiaBurbuja = (double[])lotes[i].Clone();
                Stopwatch swBurbuja = Stopwatch.StartNew(); // crea e inicia el cronometro en una sola linea
                long compBurbuja = AlgoritmosOrdenamiento.OrdenarBurbuja(copiaBurbuja);
                swBurbuja.Stop();

                double[] copiaQuick = (double[])lotes[i].Clone();
                Stopwatch swQuick = Stopwatch.StartNew();
                long compQuick = AlgoritmosOrdenamiento.OrdenarQuicksort(copiaQuick, 0, copiaQuick.Length - 1);
                swQuick.Stop();

                bool burbujaOk = AlgoritmosOrdenamiento.EstaOrdenadoAscendente(copiaBurbuja);
                // verifico que Quicksort quede ordenado y que coincida exactamente con Burbuja
                bool quickOk = AlgoritmosOrdenamiento.EstaOrdenadoAscendente(copiaQuick) &&
                               AlgoritmosOrdenamiento.SonArreglosIguales(copiaBurbuja, copiaQuick);

                resultados[idx++] = new ResultadoPrueba // idx++ asigna el valor actual y luego suma 1
                {
                    OrdenInicial = nombresOrden[i],
                    Algoritmo = "Burbuja",
                    Comparaciones = compBurbuja,
                    TiempoMs = swBurbuja.Elapsed.TotalMilliseconds, // tiempo total en milisegundos con decimales
                    OrdenCorrecto = burbujaOk
                };

                resultados[idx++] = new ResultadoPrueba
                {
                    OrdenInicial = nombresOrden[i],
                    Algoritmo = "Quicksort",
                    Comparaciones = compQuick,
                    TiempoMs = swQuick.Elapsed.TotalMilliseconds,
                    OrdenCorrecto = quickOk
                };
            }

            Console.WriteLine("\nUnidad de tiempo reportada: Milisegundos (ms) con Stopwatch\n");
            ImprimirTabla(resultados);
            ImprimirJustificacion(resultados);
        }

        private static void ImprimirTabla(ResultadoPrueba[] resultados)
        {
            Console.WriteLine("--------------------------------------------------------------------------------");
            // el numero negativo despues de la coma alinea a la izquierda y reserva ancho de columna
            Console.WriteLine($"{"Orden Inicial",-14} | {"Algoritmo",-10} | {"Ordenado",-9} | {"Comparaciones",-15} | {"Tiempo (ms)",-12}");
            Console.WriteLine("--------------------------------------------------------------------------------");

            for (int i = 0; i < resultados.Length; i++)
            {
                ResultadoPrueba r = resultados[i];
                string estado = r.OrdenCorrecto ? "SI" : "NO"; // operador ternario: condicion ? si_verdad : si_falso
                // :N0 pone separadores de miles y :F4 muestra 4 decimales
                Console.WriteLine($"{r.OrdenInicial,-14} | {r.Algoritmo,-10} | {estado,-9} | {r.Comparaciones,-15:N0} | {r.TiempoMs,-12:F4}");
            }

            Console.WriteLine("--------------------------------------------------------------------------------\n");
        }

        private static void ImprimirJustificacion(ResultadoPrueba[] r)
        {
            Console.WriteLine("=== INTERPRETACION Y JUSTIFICACION PARA EL CASO ===");
            Console.WriteLine("Caso: Ordenar mediciones de temperatura (°C) simuladas.");
            Console.WriteLine($"- Aleatorio: Burbuja hizo {r[0].Comparaciones:N0} comparaciones vs Quicksort {r[1].Comparaciones:N0}.");
            Console.WriteLine($"- Ascendente: Burbuja hizo {r[2].Comparaciones:N0} comparaciones vs Quicksort {r[3].Comparaciones:N0}.");
            Console.WriteLine($"- Descendente: Burbuja hizo {r[4].Comparaciones:N0} comparaciones vs Quicksort {r[5].Comparaciones:N0}.");
            Console.WriteLine("\nAlgoritmo elegido: QUICKSORT.");
            Console.WriteLine("Por que: Para procesar lecturas de temperatura que pueden llegar desordenadas o");
            Console.WriteLine("en orden inverso y crecer en volumen, Quicksort ofrece mejor rendimiento general");
            Console.WriteLine("promedio O(n log n) frente a O(n^2) de Burbuja, realizando muchas menos comparaciones.\n");
        }
    }
}