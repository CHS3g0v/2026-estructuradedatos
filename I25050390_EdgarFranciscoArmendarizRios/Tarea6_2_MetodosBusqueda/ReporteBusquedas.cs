



using System;
using System.Diagnostics;
namespace Tarea6_2_MetodosBusqueda
{
    internal static class ReporteBusquedas
    
    {
        public static void EjecutarComparativa(int cantidadClaves)
        {
            // 1. Mismo conjunto de claves unicas para los tres metodos
            int[] clavesOriginales = GestorClaves.GenerarClavesUnicas(cantidadClaves, 2026);

            // Trabajo previo 1: Ordenar copia para Busqueda Binaria
            Stopwatch swOrdenar = Stopwatch.StartNew();
            int[] clavesOrdenadas = GestorClaves.ObtenerCopiaOrdenada(clavesOriginales);
            swOrdenar.Stop();

            // Trabajo previo 2: Construir Tabla Hash sencilla (capacidad menor para provocar colisiones)
            int tamTabla = Math.Max(7, cantidadClaves / 3);
            Stopwatch swHash = Stopwatch.StartNew();
            TablaHashSencilla tablaHash = new TablaHashSencilla(tamTabla);
            for (int i = 0; i < clavesOriginales.Length; i++)
            {
                tablaHash.Insertar(clavesOriginales[i]);
            }
            swHash.Stop();

            // Casos de prueba: Presente, Ausente y Colision
            int clavePresente = clavesOriginales[cantidadClaves / 2];
            int claveAusente = GestorClaves.GenerarClaveAusente(clavesOriginales);

            bool hayColision = GestorClaves.BuscarParEnColision(
                clavesOriginales, tamTabla, out int colClaveA, out int colClaveB, out int cubetaColision);

            Console.WriteLine("\n=== TRABAJO PREVIO (PREPARACION DE ESTRUCTURAS) ===");
            Console.WriteLine($"- Ordenar copia para Binaria: {swOrdenar.Elapsed.TotalMilliseconds:F4} ms");
            Console.WriteLine($"- Construir Tabla Hash ({tamTabla} cubetas): {swHash.Elapsed.TotalMilliseconds:F4} ms\n");

            Console.WriteLine("=== PRUEBAS DE CONSULTA (COMPARACIONES ENTRE CLAVES) ===");
            Console.WriteLine($"{"Caso",-16} | {"Clave",-7} | {"Metodo",-12} | {"Encontrado",-10} | {"Comparaciones",-13}");
            Console.WriteLine("-------------------------------------------------------------------------");

            // Caso 1: Clave presente
            MostrarFilaTripla($"Presente", clavePresente, clavesOriginales, clavesOrdenadas, tablaHash);

            // Caso 2: Clave ausente
            MostrarFilaTripla($"Ausente", claveAusente, clavesOriginales, clavesOrdenadas, tablaHash);

            // Caso 3: Colision en Tabla Hash (dos claves distintas en la misma cubeta)
            if (hayColision)
            {
                Console.WriteLine($"\n[Caso de Colision] Folios {colClaveA} y {colClaveB} caen en la cubeta {cubetaColision} ({colClaveA} % {tamTabla} == {colClaveA % tamTabla} y {colClaveB} % {tamTabla} == {colClaveB % tamTabla}):");
                MostrarFilaTripla($"Colision ({colClaveB})", colClaveB, clavesOriginales, clavesOrdenadas, tablaHash);
            }

            Console.WriteLine("-------------------------------------------------------------------------\n");
            ImprimirAnalisisPreparacionYEleccion();
        }

        private static void MostrarFilaTripla(
            string etiquetaCaso,
            int objetivo,
            int[] originales,
            int[] ordenados,
            TablaHashSencilla tabla)
        {
            bool encSec = AlgoritmosBusqueda.BusquedaSecuencial(originales, objetivo, out long compSec);
            bool encBin = AlgoritmosBusqueda.BusquedaBinaria(ordenados, objetivo, out long compBin);
            bool encHash = tabla.Buscar(objetivo, out long compHash, out int cubeta, out int elemsCubeta);

            Console.WriteLine($"{etiquetaCaso,-16} | {objetivo,-7} | {"Secuencial",-12} | {(encSec ? "SI" : "NO"),-10} | {compSec,-13}");
            Console.WriteLine($"{etiquetaCaso,-16} | {objetivo,-7} | {"Binaria",-12} | {(encBin ? "SI" : "NO"),-10} | {compBin,-13}");
            Console.WriteLine($"{etiquetaCaso,-16} | {objetivo,-7} | {"Hash",-12} | {(encHash ? "SI" : "NO"),-10} | {compHash,-13} (Cubeta {cubeta}, {elemsCubeta} elem.)");
        }

        private static void ImprimirAnalisisPreparacionYEleccion()
        {
            Console.WriteLine("=== IMPACTO DEL TRABAJO PREVIO Y JUSTIFICACION ===");
            Console.WriteLine("1. Una sola consulta:");
            Console.WriteLine("   - Secuencial no requiere preparacion previa (0 ms extra), por lo que en 1 sola");
            Console.WriteLine("     busqueda en un arreglo chico puede convenir si no volveras a consultar.");
            Console.WriteLine("   - Binaria exige ordenar antes O(n log n) y Hash exige construir la tabla O(n),");
            Console.WriteLine("     lo que añade un costo inicial que en una sola consulta puede superar la consulta.");
            Console.WriteLine("\n2. Muchas consultas:");
            Console.WriteLine("   - El costo de ordenar o construir la tabla se amortiza entre todas las busquedas.");
            Console.WriteLine("   - Binaria pasa de O(n) a O(log n) por consulta y Hash logra tiempos cercanos a");
            Console.WriteLine("     O(1) promedio (dependiendo de colisiones).");
            Console.WriteLine("\n3. Eleccion para el caso (Folios de reportes de alumbrado):");
            Console.WriteLine("   - Elegiria la TABLA HASH (con encadenamiento) para consultas frecuentes por folio");
            Console.WriteLine("     en un sistema de reportes, ya que localiza registros casi en O(1) sin depender");
            Console.WriteLine("     de reordenar todo el catalogo cada vez que llegan nuevos reportes.\n");
        }
    }
}
