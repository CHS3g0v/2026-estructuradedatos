using System;
using System.Collections.Generic;

namespace BusquedaRegistros
{
    public class RegistroInventario
    {
        public int NumeroInventario { get; set; }
        public string Equipo { get; set; }
        public string Ubicacion { get; set; }

        public RegistroInventario(int numeroInventario, string equipo, string ubicacion)
        {
            NumeroInventario = numeroInventario;
            Equipo = equipo;
            Ubicacion = ubicacion;
        }
    }

    public class TablaHashSimple
    {
        private readonly LinkedList<RegistroInventario>[] _cubetas;
        private readonly int _capacidad;

        public TablaHashSimple(int capacidad)
        {
            _capacidad = capacidad;
            _cubetas = new LinkedList<RegistroInventario>[capacidad];
            for (int i = 0; i < capacidad; i++)
            {
                _cubetas[i] = new LinkedList<RegistroInventario>();
            }
        }

        public int CalcularPosicion(int clave)
        {
            return Math.Abs(clave) % _capacidad;
        }

        public void Insertar(RegistroInventario registro)
        {
            int indice = CalcularPosicion(registro.NumeroInventario);
            _cubetas[indice].AddLast(registro);
        }

        public (RegistroInventario registro, int comparaciones, int indice, bool huboColision) Buscar(int clave)
        {
            int indice = CalcularPosicion(clave);
            int comparaciones = 0;
            bool huboColision = _cubetas[indice].Count > 1;

            foreach (var item in _cubetas[indice])
            {
                comparaciones++;
                if (item.NumeroInventario == clave)
                {
                    return (item, comparaciones, indice, huboColision);
                }
            }

            return (null, comparaciones, indice, huboColision);
        }

        public int ObtenerClaveConColision()
        {
            for (int i = 0; i < _capacidad; i++)
            {
                if (_cubetas[i].Count > 1)
                {
                    return _cubetas[i].Last.Value.NumeroInventario;
                }
            }
            return -1;
        }

        public void MostrarCubetas()
        {
            Console.WriteLine("\n=== ESTADO DE LA TABLA HASH (CUBETAS Y COLISIONES) ===");
            for (int i = 0; i < _capacidad; i++)
            {
                Console.Write($"Cubeta [{i:D2}]: ");
                if (_cubetas[i].Count == 0)
                {
                    Console.WriteLine("(vacía)");
                }
                else
                {
                    List<string> elementos = new List<string>();
                    foreach (var reg in _cubetas[i])
                    {
                        elementos.Add($"{reg.NumeroInventario} ({reg.Equipo})");
                    }
                    string marcaColision = _cubetas[i].Count > 1 ? " [COLISIÓN]" : "";
                    Console.WriteLine(string.Join(" -> ", elementos) + marcaColision);
                }
            }
        }
    }

    class Program
    {
        static (RegistroInventario registro, int comparaciones) BusquedaSecuencial(RegistroInventario[] datos, int clave)
        {
            int comparaciones = 0;
            for (int i = 0; i < datos.Length; i++)
            {
                comparaciones++;
                if (datos[i].NumeroInventario == clave)
                {
                    return (datos[i], comparaciones);
                }
            }
            return (null, comparaciones);
        }

        static (RegistroInventario registro, int comparaciones) BusquedaBinaria(RegistroInventario[] datosOrdenados, int clave)
        {
            int comparaciones = 0;
            int izquierda = 0;
            int derecha = datosOrdenados.Length - 1;

            while (izquierda <= derecha)
            {
                int medio = izquierda + (derecha - izquierda) / 2;
                comparaciones++;

                if (datosOrdenados[medio].NumeroInventario == clave)
                {
                    return (datosOrdenados[medio], comparaciones);
                }
                else if (datosOrdenados[medio].NumeroInventario < clave)
                {
                    izquierda = medio + 1;
                }
                else
                {
                    derecha = medio - 1;
                }
            }

            return (null, comparaciones);
        }

        static void EjecutarComparacionClave(
            int claveActual,
            string etiqueta,
            RegistroInventario[] arregloOriginal,
            RegistroInventario[] arregloOrdenado,
            TablaHashSimple tablaHash)
        {
            Console.WriteLine($"\n--- {etiqueta}: {claveActual} ---");

            var resSec = BusquedaSecuencial(arregloOriginal, claveActual);
            Console.WriteLine($"[Secuencial] Encontrado: {(resSec.registro != null ? "Sí (" + resSec.registro.Equipo + " - " + resSec.registro.Ubicacion + ")" : "No")} | Comparaciones: {resSec.comparaciones}");

            var resBin = BusquedaBinaria(arregloOrdenado, claveActual);
            Console.WriteLine($"[Binaria]    Encontrado: {(resBin.registro != null ? "Sí (" + resBin.registro.Equipo + " - " + resBin.registro.Ubicacion + ")" : "No")} | Comparaciones: {resBin.comparaciones}");

            var resHash = tablaHash.Buscar(claveActual);
            Console.WriteLine($"[Tabla Hash] Encontrado: {(resHash.registro != null ? "Sí (" + resHash.registro.Equipo + " - " + resHash.registro.Ubicacion + ")" : "No")} | Comparaciones: {resHash.comparaciones} | Cubeta: {resHash.indice} | Colisión en cubeta: {(resHash.huboColision ? "Sí" : "No")}");
        }

        static void Main(string[] args)
        {
            const int totalRegistros = 30;
            const int capacidadHash = 15;
            Random random = new Random();

            HashSet<int> clavesUnicas = new HashSet<int>();
            while (clavesUnicas.Count < totalRegistros)
            {
                clavesUnicas.Add(random.Next(1000, 9999));
            }

            string[] tiposEquipo = { "Laptop", "Switch", "Router", "Servidor", "Monitor", "Impresora" };
            string[] areas = { "Laboratorio A", "Soporte Técnico", "Redes", "Dirección", "Contabilidad" };

            RegistroInventario[] arregloOriginal = new RegistroInventario[totalRegistros];
            int idx = 0;
            foreach (int clave in clavesUnicas)
            {
                string equipo = $"{tiposEquipo[idx % tiposEquipo.Length]} #{idx + 1}";
                string ubicacion = areas[idx % areas.Length];
                arregloOriginal[idx] = new RegistroInventario(clave, equipo, ubicacion);
                idx++;
            }

            RegistroInventario[] arregloOrdenado = (RegistroInventario[])arregloOriginal.Clone();
            Array.Sort(arregloOrdenado, (a, b) => a.NumeroInventario.CompareTo(b.NumeroInventario));

            TablaHashSimple tablaHash = new TablaHashSimple(capacidadHash);
            foreach (var reg in arregloOriginal)
            {
                tablaHash.Insertar(reg);
            }

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n========================================================");
                Console.WriteLine("   MENÚ DE BÚSQUEDA DE REGISTROS (INVENTARIO EQUIPOS)");
                Console.WriteLine("========================================================");
                Console.WriteLine("1. Mostrar todos los registros generados");
                Console.WriteLine("2. Mostrar estructura de la Tabla Hash (ver colisiones)");
                Console.WriteLine("3. Buscar una clave manualmente en los 3 métodos");
                Console.WriteLine("4. Ejecutar pruebas automáticas (presente, colisión, ausente)");
                Console.WriteLine("5. Ver reporte del impacto del trabajo previo");
                Console.WriteLine("6. Salir");
                Console.Write("Selecciona una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("\n=== REGISTROS GENERADOS (ORDEN ORIGINAL vs ORDENADO) ===");
                        for (int i = 0; i < totalRegistros; i++)
                        {
                            Console.WriteLine($"[{i + 1:D2}] Original: {arregloOriginal[i].NumeroInventario} ({arregloOriginal[i].Equipo}) \t| Ordenado: {arregloOrdenado[i].NumeroInventario} ({arregloOrdenado[i].Equipo})");
                        }
                        break;

                    case "2":
                        tablaHash.MostrarCubetas();
                        break;

                    case "3":
                        Console.Write("\nIngresa el número de inventario (clave entera) a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int claveUsuario))
                        {
                            EjecutarComparacionClave(claveUsuario, "BÚSQUEDA MANUAL", arregloOriginal, arregloOrdenado, tablaHash);
                        }
                        else
                        {
                            Console.WriteLine("Entrada inválida. Por favor ingresa un número entero.");
                        }
                        break;

                    case "4":
                        int clavePresente = arregloOriginal[totalRegistros / 2].NumeroInventario;
                        int claveColision = tablaHash.ObtenerClaveConColision();
                        int claveAusente = 99999;

                        EjecutarComparacionClave(clavePresente, "CLAVE PRESENTE", arregloOriginal, arregloOrdenado, tablaHash);
                        if (claveColision != -1)
                        {
                            EjecutarComparacionClave(claveColision, "CLAVE PRESENTE CON COLISIÓN", arregloOriginal, arregloOrdenado, tablaHash);
                        }
                        EjecutarComparacionClave(claveAusente, "CLAVE AUSENTE", arregloOriginal, arregloOrdenado, tablaHash);
                        break;

                    case "5":
                        Console.WriteLine("\n=== REPORTE DE IMPACTO DEL TRABAJO PREVIO ===");
                        Console.WriteLine("1. Una sola consulta: La búsqueda secuencial resulta más conveniente en tiempo total porque no requiere costo de preparación previo O(1), mientras que ordenar el arreglo toma O(n log n) y construir la tabla hash toma O(n).");
                        Console.WriteLine("2. Muchas consultas: El costo previo de ordenar O(n log n) para búsqueda binaria o construir la tabla hash O(n) se amortiza rápidamente, permitiendo consultas en O(log n) y O(1) promedio respectivamente frente al costo acumulado O(k * n) de realizar k búsquedas secuenciales.");
                        break;

                    case "6":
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