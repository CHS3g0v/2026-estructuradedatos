using System;

namespace Tarea5_2_BurbujaVsQuicksort
{
    internal class Program 
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // para que imprima bien el simbolo °C

            int cantidadLecturas = 1000; // empiezo con 1000 lecturas de prueba
            int opcion = 0;

            do
            {
                Console.WriteLine("==========================================================");
                Console.WriteLine("   TAREA 5.2 - BURBUJA VS QUICKSORT (TEMPERATURAS °C)");
                Console.WriteLine("==========================================================");
                Console.WriteLine($"Lecturas simuladas actuales: {cantidadLecturas}"); // el $ permite meter variables directo en el texto
                Console.WriteLine("1. Ejecutar comparativa completa (Aleatorio, Ascendente y Descendente)");
                Console.WriteLine("2. Cambiar cantidad de mediciones de temperatura");
                Console.WriteLine("3. Salir");
                Console.Write("Elige una opcion: ");

                string? entrada = Console.ReadLine(); // el ? indica que ReadLine puede devolver null sin dar advertencia
                if (!int.TryParse(entrada, out opcion)) // TryParse intenta convertir a int y saca el resultado en 'opcion' sin tronar si ponen letras
                {
                    Console.WriteLine("\nIngresa un numero valido del 1 al 3.\n");
                    opcion = 0;
                    continue; // brinca directo a la siguiente vuelta del do-while
                }

                switch (opcion)
                {
                    case 1:
                        ReportesComparativa.EjecutarComparativa(cantidadLecturas); // metodo static: se llama con el nombre de la clase sin hacer 'new'
                        break;
                    case 2:
                        cantidadLecturas = DatosTemperatura.SolicitarCantidad();
                        break;
                    case 3:
                        Console.WriteLine("\nSaliendo del programa...\n");
                        break;
                    default:
                        Console.WriteLine("\nOpcion no valida. Intenta de nuevo.\n");
                        break;
                }

            } while (opcion != 3);
        }
    }
}