using System;
using System.Diagnostics;

namespace ComparacionOrdenamiento
{
    class Program
    {
        static long OrdenarBurbuja(double[] datos)
        {
            long comparaciones = 0;
            int n = datos.Length;

            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    comparaciones++;
                    if (datos[j] > datos[j + 1])
                    {
                        double temp = datos[j];
                        datos[j] = datos[j + 1];
                        datos[j + 1] = temp;
                        huboIntercambio = true;
                    }
                }
                if (!huboIntercambio)
                    break;
            }

            return comparaciones;
        }

        static long OrdenarQuicksort(double[] datos)
        {
            long comparaciones = 0;
            QuicksortRecursivo(datos, 0, datos.Length - 1, ref comparaciones);
            return comparaciones;
        }

        static void QuicksortRecursivo(double[] datos, int izquierda, int derecha, ref long comparaciones)
        {
            if (izquierda < derecha)
            {
                int indicePivote = Particionar(datos, izquierda, derecha, ref comparaciones);
                QuicksortRecursivo(datos, izquierda, indicePivote - 1, ref comparaciones);
                QuicksortRecursivo(datos, indicePivote + 1, derecha, ref comparaciones);
            }
        }

        static int Particionar(double[] datos, int izquierda, int derecha, ref long comparaciones)
        {
            int medio = izquierda + (derecha - izquierda) / 2;
            double tempMedio = datos[medio];
            datos[medio] = datos[derecha];
            datos[derecha] = tempMedio;

            double pivote = datos[derecha];
            int i = izquierda - 1;

            for (int j = izquierda; j < derecha; j++)
            {
                comparaciones++;
                if (datos[j] <= pivote)
                {
                    i++;
                    double temp = datos[i];
                    datos[i] = datos[j];
                    datos[j] = temp;
                }
            }

            double tempPivote = datos[i + 1];
            datos[i + 1] = datos[derecha];
            datos[derecha] = tempPivote;

            return i + 1;
        }

        static bool EstaOrdenado(double[] datos)
        {
            for (int i = 0; i < datos.Length - 1; i++)
            {
                if (datos[i] > datos[i + 1])
                    return false;
            }
            return true;
        }

        static (double[] aleatoria, double[] ascendente, double[] descendente) GenerarConjuntos(int cantidad)
        {
            Random random = new Random();
            double[] baseAleatoria = new double[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                baseAleatoria[i] = Math.Round(15.0 + random.NextDouble() * 30.0, 2);
            }

            double[] baseAscendente = (double[])baseAleatoria.Clone();
            Array.Sort(baseAscendente);

            double[] baseDescendente = (double[])baseAscendente.Clone();
            Array.Reverse(baseDescendente);

            return (baseAleatoria, baseAscendente, baseDescendente);
        }

        static void EjecutarTablaComparativa(double[] baseAleatoria, double[] baseAscendente, double[] baseDescendente)
        {
            string[] escenarios = { "Aleatorio", "Ascendente", "Descendente" };
            double[][] conjuntos = { baseAleatoria, baseAscendente, baseDescendente };

            Console.WriteLine("\n=== TABLA COMPARATIVA: MEDICIONES DE TEMPERATURA (°C) ===");
            Console.WriteLine($"Cantidad de registros por prueba: {baseAleatoria.Length}\n");
            Console.WriteLine("{0,-13} | {1,-10} | {2,14} | {3,16} | {4,-10}",
                "Escenario", "Algoritmo", "Comparaciones", "Tiempo (ms)", "Ordenado");
            Console.WriteLine(new string('-', 74));

            for (int i = 0; i < escenarios.Length; i++)
            {
                double[] copiaBurbuja = (double[])conjuntos[i].Clone();
                Stopwatch swBurbuja = Stopwatch.StartNew();
                long compBurbuja = OrdenarBurbuja(copiaBurbuja);
                swBurbuja.Stop();
                double msBurbuja = swBurbuja.Elapsed.TotalMilliseconds;
                bool okBurbuja = EstaOrdenado(copiaBurbuja);

                Console.WriteLine("{0,-13} | {1,-10} | {2,14:N0} | {3,16:F4} | {4,-10}",
                    escenarios[i], "Burbuja", compBurbuja, msBurbuja, okBurbuja ? "Sí" : "No");

                double[] copiaQuicksort = (double[])conjuntos[i].Clone();
                Stopwatch swQuicksort = Stopwatch.StartNew();
                long compQuicksort = OrdenarQuicksort(copiaQuicksort);
                swQuicksort.Stop();
                double msQuicksort = swQuicksort.Elapsed.TotalMilliseconds;
                bool okQuicksort = EstaOrdenado(copiaQuicksort);

                Console.WriteLine("{0,-13} | {1,-10} | {2,14:N0} | {3,16:F4} | {4,-10}",
                    escenarios[i], "Quicksort", compQuicksort, msQuicksort, okQuicksort ? "Sí" : "No");

                Console.WriteLine(new string('-', 74));
            }
        }

        static void ProbarEscenarioIndividual(string nombreEscenario, double[] datosBase)
        {
            Console.WriteLine($"\n=== PRUEBA INDIVIDUAL: ORDEN {nombreEscenario.ToUpper()} ({datosBase.Length} registros) ===");

            double[] copiaBurbuja = (double[])datosBase.Clone();
            Stopwatch swBurbuja = Stopwatch.StartNew();
            long compBurbuja = OrdenarBurbuja(copiaBurbuja);
            swBurbuja.Stop();

            double[] copiaQuicksort = (double[])datosBase.Clone();
            Stopwatch swQuicksort = Stopwatch.StartNew();
            long compQuicksort = OrdenarQuicksort(copiaQuicksort);
            swQuicksort.Stop();

            Console.WriteLine($"[Burbuja]   Comparaciones: {compBurbuja:N0} | Tiempo: {swBurbuja.Elapsed.TotalMilliseconds:F4} ms | Verificado: {(EstaOrdenado(copiaBurbuja) ? "Sí" : "No")}");
            Console.WriteLine($"[Quicksort] Comparaciones: {compQuicksort:N0} | Tiempo: {swQuicksort.Elapsed.TotalMilliseconds:F4} ms | Verificado: {(EstaOrdenado(copiaQuicksort) ? "Sí" : "No")}");

            int mostrar = Math.Min(10, copiaQuicksort.Length);
            Console.Write("Primeros valores ordenados (°C): ");
            for (int i = 0; i < mostrar; i++)
            {
                Console.Write($"{copiaQuicksort[i]:F2}°C" + (i < mostrar - 1 ? ", " : "\n"));
            }
        }

        static void Main(string[] args)
        {
            int cantidad = 2000;
            var (baseAleatoria, baseAscendente, baseDescendente) = GenerarConjuntos(cantidad);

            // Calentamiento breve del JIT
            OrdenarBurbuja(new double[] { 3.0, 1.0, 2.0 });
            OrdenarQuicksort(new double[] { 3.0, 1.0, 2.0 });

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n=========================================================");
                Console.WriteLine("   MENÚ DE ORDENAMIENTO: BURBUJA VS QUICKSORT (°C)");
                Console.WriteLine("=========================================================");
                Console.WriteLine($"1. Ejecutar tabla comparativa completa ({cantidad} datos)");
                Console.WriteLine("2. Probar escenario individual (Aleatorio / Ascendente / Descendente)");
                Console.WriteLine("3. Cambiar cantidad de mediciones simuladas");
                Console.WriteLine("4. Ver conclusión y método elegido para el caso");
                Console.WriteLine("5. Salir");
                Console.Write("Selecciona una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        EjecutarTablaComparativa(baseAleatoria, baseAscendente, baseDescendente);
                        break;

                    case "2":
                        Console.WriteLine("\nElige el orden inicial de los datos:");
                        Console.WriteLine("a) Aleatorio");
                        Console.WriteLine("b) Ascendente");
                        Console.WriteLine("c) Descendente");
                        Console.Write("Opción: ");
                        string sub = Console.ReadLine()?.Trim().ToLower();

                        if (sub == "a")
                            ProbarEscenarioIndividual("Aleatorio", baseAleatoria);
                        else if (sub == "b")
                            ProbarEscenarioIndividual("Ascendente", baseAscendente);
                        else if (sub == "c")
                            ProbarEscenarioIndividual("Descendente", baseDescendente);
                        else
                            Console.WriteLine("Subopción no válida.");
                        break;

                    case "3":
                        Console.Write("\nIngresa la nueva cantidad de mediciones (ej. 500, 2000, 5000): ");
                        if (int.TryParse(Console.ReadLine(), out int nuevaCantidad) && nuevaCantidad > 1)
                        {
                            cantidad = nuevaCantidad;
                            (baseAleatoria, baseAscendente, baseDescendente) = GenerarConjuntos(cantidad);
                            Console.WriteLine($"Se generaron {cantidad} mediciones nuevas para los 3 escenarios.");
                        }
                        else
                        {
                            Console.WriteLine("Cantidad inválida. Debe ser un número entero mayor a 1.");
                        }
                        break;

                    case "4":
                        Console.WriteLine("\n=== ELECCIÓN Y JUSTIFICACIÓN PARA EL CASO ===");
                        Console.WriteLine("Unidad de tiempo reportada: milisegundos (ms) mediante Stopwatch.Elapsed.TotalMilliseconds.");
                        Console.WriteLine("Método elegido: Quicksort.");
                        Console.WriteLine("Justificación: Para ordenar mediciones de temperatura recolectadas por sensores, Quicksort mantiene una complejidad promedio O(n log n) en los tres escenarios (aleatorio, ascendente y descendente) al usar pivote central, realizando decenas de veces menos comparaciones y ejecutándose en una fracción del tiempo respecto a Burbuja O(n²), el cual solo es competitivo cuando los datos ya vienen completamente ordenados.");
                        break;

                    case "5":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida. Intenta de nuevo.");
                        break;
                }
            }
        }
    }
}
