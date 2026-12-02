




using System;

namespace Tarea6_2_MetodosBusqueda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int cantidadClaves = 50;
            int opcion = 0;

            do
            {
                Console.WriteLine("==========================================================");
                Console.WriteLine("   TAREA 6.2 - METODOS DE BUSQUEDA (FOLIOS DE ALUMBRADO)");
                Console.WriteLine("==========================================================");
                Console.WriteLine($"Cantidad de folios unicos generados: {cantidadClaves}");
                Console.WriteLine("1. Ejecutar comparativa completa (Presentes, Ausentes, Colision)");
                Console.WriteLine("2. Cambiar cantidad de folios");
                Console.WriteLine("3. Salir");
                Console.Write("Selecciona una opcion: ");

                string? entrada = Console.ReadLine();
                if (!int.TryParse(entrada, out opcion))
                {
                    Console.WriteLine("\nEscribe un numero valido del 1 al 3.\n");
                    opcion = 0;
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        ReporteBusquedas.EjecutarComparativa(cantidadClaves);
                        break;
                    case 2:
                        cantidadClaves = GestorClaves.SolicitarCantidad();
                        break;
                    case 3:
                        Console.WriteLine("\nSaliendo del programa...\n");
                        break;
                    default:
                        Console.WriteLine("\nOpcion no valida.\n");
                        break;
                }
            } while (opcion != 3);
        }
    }
}
