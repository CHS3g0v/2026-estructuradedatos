using System;

public class Elemento
{
    public string Nombre { get; set; }
    public bool EsCarpeta { get; set; }
    public List<Elemento> Contenido { get; set; }

    public Elemento(string nombre, bool esCarpeta)
    {
        Nombre = nombre;
        EsCarpeta = esCarpeta;
        Contenido = new List<Elemento>();
    }
}

class Tema
{
    public int IdTema { get; set; }
    public string Titulo { get; set; }
    public int? IdTemaPadre { get; set; } // Null significa que es un tema principal

    public Tema(int idTema, string titulo, int? idTemaPadre)
    {
        IdTema = idTema;
        Titulo = titulo;
        IdTemaPadre = idTemaPadre;
    }
}

public class Algoritmos
{
    int iteraciones = 0;
    int elementos = 0;
    long memoriaDatos = 0;
    long memoriaArreglosAuxiliares = 0;
    string resultado = "";
    string complejidadTiempo = "";
    string complejidadEspacio = "";
    string operacionContada = "";

    private void MostrarResultados()
    {
        Console.WriteLine("\n--- RESULTADOS ---");
        Console.WriteLine($"{resultado}");
        Console.WriteLine($"Iteraciones ({operacionContada}): {iteraciones:N0}");

        Console.WriteLine("\n--- MEMORIA DE LOS ELEMENTOS ---");
        Console.WriteLine($"Cantidad de elementos: {elementos:N0}");
        Console.WriteLine($"{elementos} elementos x 4 bytes = {memoriaDatos:N0} bytes");
        Console.WriteLine($"Equivalente: {memoriaDatos / 1024.0:N2} KiB");
        Console.WriteLine($"Elementos de arreglos auxiliares: {memoriaArreglosAuxiliares:N0} bytes");

        Console.WriteLine("\n--- COMPLEJIDAD ---");
        Console.WriteLine($"{complejidadTiempo}");
        Console.WriteLine($"{complejidadEspacio}");
    }

    public void ConsultarAsiento()
    {
        // Inicialización de variables
        
        iteraciones = 0;
        elementos = 0;
        memoriaDatos = 0;
        resultado = "";
        complejidadTiempo = "Tiempo: O(1), acceso directo a una posición.";
        complejidadEspacio = "Espacio auxiliar: O(1). La matriz de entrada ocupa O(n), n = asientos.";
        operacionContada = "consultas de asiento";

        int[,] asientos =
        {
            {0,1,0,1},
            {1,0,0,1},
            {1,0,1,0},
            {1,0,0,1}
        };

        // Solicitar datos

        Console.WriteLine("Fila:");
        int.TryParse(Console.ReadLine(), out int fila);
        Console.WriteLine("Columna:");
        int.TryParse(Console.ReadLine(), out int asiento);

        // Ejecutar operaciones

        int estado = asientos[fila, asiento];

        if(estado == 1)
            resultado = "Asiento ocupado";
        else
            resultado = "Asiento disponible";

        iteraciones++;

        elementos = asientos.Length;
        memoriaDatos = (long)elementos * sizeof(int);
        
        // Imprimir resultado

        MostrarResultados();
        return;
        
    }

    public void BuscarMatricula()
    {
        // Inicialización de variables
        
        iteraciones = 0;
        elementos = 0;
        memoriaDatos = 0;
        memoriaArreglosAuxiliares = 0;
        resultado = "";
        complejidadTiempo = "Tiempo: O(log n) en el peor caso, n = matrículas.";
        complejidadEspacio = "Espacio auxiliar: O(1). El arreglo de entrada ocupa O(n).";
        operacionContada = "posiciones centrales revisadas";

        int[] matriculas = { 10, 20, 30, 40, 50, 60, 70, 80 };
        elementos = matriculas.Length;
        memoriaDatos = (long)elementos * sizeof(int);

        // Solicitar datos

        Console.WriteLine("Matrícula a buscar:");
        if (!int.TryParse(Console.ReadLine(), out int buscada))
        {
            Console.WriteLine("Escribe una matrícula numérica.");
            return;
        }

        // Ejecutar operaciones (el arreglo ya está ordenado)

        int inicio = 0;
        int fin = matriculas.Length - 1;
        resultado = "Matrícula no encontrada";

        while (inicio <= fin)
        {
            int medio = inicio + (fin - inicio) / 2;
            iteraciones++;

            if (matriculas[medio] == buscada)
            {
                resultado = $"Matrícula encontrada en la posición {medio}";
                break;
            }

            if (buscada > matriculas[medio])
                inicio = medio + 1;
            else
                fin = medio - 1;
        }

        // Imprimir resultado

        MostrarResultados();
        return;
        
    }

    public void CalcularTotal()
    {
        // Inicialización de variables

        iteraciones = 0;
        elementos = 0;
        memoriaDatos = 0;
        memoriaArreglosAuxiliares = 0;
        resultado = "";
        complejidadTiempo = "Tiempo: O(n), n = productos.";
        complejidadEspacio = "Espacio auxiliar: O(1). El arreglo de entrada ocupa O(n).";
        operacionContada = "grupos de estudiantes sumados";

        // Total de estudiantes por grupo.
        int[] toalesPorGrupo = { 100, 50, 200, 80 };
        elementos = toalesPorGrupo.Length;
        memoriaDatos = (long)elementos * sizeof(int);

        // Solicitar datos
        // Se utilizan los totales por grupo.

        // Ejecutar operaciones

        long total = 0;

        for (int i = 0; i < toalesPorGrupo.Length; i++)
        {
            total += toalesPorGrupo[i];
            iteraciones++;
        }

        resultado = $"Total de estudiantes: {total:N0}";

        // Imprimir resultado

        MostrarResultados();
        return;
        
    }

    public void OrdenarAlumnosPorCalificacion()
    {
        // Inicialización de variables
        // Complejidad real: C(n)= (n^2/2) - (n/2)

        iteraciones = 0;
        elementos = 0;
        memoriaDatos = 0;
        memoriaArreglosAuxiliares = 0;
        resultado = "";
        complejidadTiempo = "Tiempo: O(n²), n = calificaciones.";
        complejidadEspacio = "Espacio auxiliar: O(1), una variable para intercambiar.";
        operacionContada = "comparaciones entre calificaciones vecinas";

        int[] calificaciones = { 90, 70, 100, 80, 60 };

        elementos = calificaciones.Length;
        memoriaDatos = (long)elementos * sizeof(int);

        // Solicitar datos
        // Se utilizan las calificaciones del ejemplo.

        // Ejecutar operaciones: ordenamiento Burbuja

        for (int i = 0; i < calificaciones.Length - 1; i++)
        {
            for (int j = 0; j < calificaciones.Length - 1 - i; j++)
            {
                iteraciones++;

                if (calificaciones[j] > calificaciones[j + 1])
                {
                    int temporal = calificaciones[j];
                    calificaciones[j] = calificaciones[j + 1];
                    calificaciones[j + 1] = temporal;
                }
            }
        }

        resultado = "Calificaciones de menor a mayor: " + string.Join(", ", calificaciones);

        // Imprimir resultado

        MostrarResultados();
        return;
    }

    public void DetectarAlumnosDuplicados()
    {
        // Inicialización de variables
        // Complejidad real: C(n) = (n-1)+(n-2)+...+1 = n(n-1)/2

        iteraciones = 0;
        elementos = 0;
        memoriaDatos = 0;
        memoriaArreglosAuxiliares = 0;
        resultado = "";
        complejidadTiempo = "Tiempo: O(n^2), n = matrículas.";
        complejidadEspacio = "Espacio auxiliar: O(1). El arreglo de entrada ocupa O(n).";
        operacionContada = "comparaciones entre pares";

        // Se comparan matrículas para evitar confundir nombres iguales.
        int[] matriculas = { 10, 20, 10, 30, 20 };
        elementos = matriculas.Length;
        memoriaDatos = (long)elementos * sizeof(int);

        // Solicitar datos
        // Se utilizan las matrículas del ejemplo.

        // Ejecutar operaciones

        int paresDuplicados = 0;

        for (int i = 0; i < matriculas.Length; i++)
        {
            for (int j = i + 1; j < matriculas.Length; j++)
            {
                iteraciones++;

                if (matriculas[i] == matriculas[j])
                    paresDuplicados++;
            }
        }

        // Si una matrícula aparece tres veces, forma tres pares iguales.
        resultado = $"Pares de registros con la misma matrícula: {paresDuplicados}";

        // Imprimir resultado

        MostrarResultados();
        return;
        
    }

    public void EncontrarGruposDeAlumnos()
    {
        // Inicialización de variables

        iteraciones = 0;
        elementos = 0;
        memoriaDatos = 0;
        memoriaArreglosAuxiliares = 0;
        resultado = "";
        complejidadTiempo = "Tiempo: O(n^3), n = alumnos por semestre.";
        complejidadEspacio = "Espacio auxiliar: O(1). Los datos ocupan O(n).";
        operacionContada = "equipos posibles revisados";

        // Matrículas de los alumnos de cada semestre.

        int[] primero = { 101, 102, 103, 104, 105, 106, 107, 108, 109, 110 };
        int[] tercero = { 301, 302, 303, 304, 305, 306, 307, 308, 309, 310 };
        int[] quinto  = { 501, 502, 503, 504, 505, 506, 507, 508, 509, 510 };

        elementos = primero.Length + tercero.Length + quinto.Length;
        memoriaDatos = (long)elementos * sizeof(int);

        // Solicitar datos
        // Se utilizan los alumnos del ejemplo.

        // Ejecutar operaciones
        // Cada equipo contiene un alumno de cada semestre.

        int grupos = 0;

        for (int i = 0; i < primero.Length; i++)
        {
            for (int j = 0; j < tercero.Length; j++)
            {
                for (int k = 0; k < quinto.Length; k++)
                {
                    // Equipo: primero[i], tercero[j], quinto[k].
                    grupos++;
                    iteraciones++;
                }
            }
        }

        resultado = $"Alumnos por semestre: {primero.Length}\n" +
                    $"Total de alumnos: {elementos}\n" +
                    $"Equipos posibles: {grupos:N0}";

        // Imprimir resultado

        MostrarResultados();
        return;
        
    }
    public void OrdenarAlumnosPorCalificacionQuickSort()
    {
        // Inicialización de variables
        // Tiempo promedio: O(n log n). Peor caso: O(n²).
        // Espacio auxiliar: pila de llamadas recursivas.

        iteraciones = 0;
        elementos = 0;
        memoriaDatos = 0;
        memoriaArreglosAuxiliares = 0;
        resultado = "";
        complejidadTiempo = "Tiempo: O(n log n) en promedio; O(n²) en el peor caso.";
        complejidadEspacio = "Espacio auxiliar: O(log n) en promedio; O(n) en el peor caso, por la recursividad.";
        operacionContada = "comparaciones de calificaciones contra la de referencia";

        int[] calificaciones = { 90, 70, 100, 80, 60 };

        elementos = calificaciones.Length;
        memoriaDatos = (long)elementos * sizeof(int);

        // Solicitar datos
        // Se utilizan las calificaciones del ejemplo.

        // Ejecutar operaciones: ordenamiento Quick Sort

        OrdenarRecursivoRapido(calificaciones, 0, calificaciones.Length - 1);

        resultado = "Calificaciones de menor a mayor: " + string.Join(", ", calificaciones);

        // Imprimir resultado

        MostrarResultados();
        return;
    }

    public void OrdenarRecursivoRapido(int[] calificaciones, int inicio, int fin)
    {
        // Caso base: con cero o un elemento no es necesario ordenar.

        if (inicio >= fin)
            return;

        // Colocar el pivote (calificación de referencia) en su posición definitiva .

        int indicePivote = Particionar(calificaciones, inicio, fin);

        // Ordenar las partes que quedan a ambos lados del pivote.
        // Estas partes no necesariamente tienen el mismo tamaño.

        OrdenarRecursivoRapido(calificaciones, inicio, indicePivote - 1);
        OrdenarRecursivoRapido(calificaciones, indicePivote + 1, fin);
    }

    private int Particionar(int[] calificaciones, int inicio, int fin)
    {
        int calificacionReferencia = calificaciones[fin];
        int i = inicio - 1;

        for (int j = inicio; j < fin; j++)
        {
            // Contar cada comparación contra el pivote,
            // independientemente de si ocurre un intercambio.

            iteraciones++;

            if (calificaciones[j] < calificacionReferencia)
            {
                i++;

                int temp = calificaciones[i];
                calificaciones[i] = calificaciones[j];
                calificaciones[j] = temp;
            }
        }

        // Colocar el pivote después de los elementos menores que él.

        int temp2 = calificaciones[i + 1];
        calificaciones[i + 1] = calificaciones[fin];
        calificaciones[fin] = temp2;

        return i + 1;
    }
    
    public void ConsultarTemario()
    {
        // Inicialización de variables
        
        iteraciones = 0;
        elementos = 0;
        memoriaDatos = 0;
        resultado = "";
        complejidadTiempo = "Tiempo: O(n)";
        complejidadEspacio = "Espacio auxiliar: O(n)";
        operacionContada = "niveles en el temario";

        List<Tema> listaPlanaTemario = new List<Tema>()
        {
            new Tema(4, "Introducción a las Variables", 2),
            new Tema(1, "Bienvenida al Curso", null),
            new Tema(5, "Estructuras de Control", null),
            new Tema(2, "Programación Básica", null),
            new Tema(6, "Bucles While", 5),
            new Tema(3, "Configuración del Entorno", 1),
            new Tema(7, "Bucles Anidados Complejos", 6), 
            new Tema(8, "Introducción a los ciclos", 2)
        };


        // Solicitar datos



        // Ejecutar operaciones

        Console.WriteLine("--- TEMARIO UNIVERSITARIO RECONSTRUIDO ---\n");

        // Iniciamos la recursividad buscando los temas principales (los que no tienen padre)
        List<Tema> temasPrincipales = listaPlanaTemario.Where(t => t.IdTemaPadre == null).ToList();

        int contadorPrincipal = 1;
        foreach (Tema temaRaiz in temasPrincipales)
        {
            // Llamamos al método recursivo para que pinte ese tema y toda su descendencia
            ImprimirTemarioRecursivo(temaRaiz, listaPlanaTemario, contadorPrincipal.ToString());
            contadorPrincipal++;
            iteraciones++;
        }

        iteraciones++;

        elementos = listaPlanaTemario.Count();
        memoriaDatos = (long)elementos * sizeof(int);
        
        // Imprimir resultado

        //MostrarResultados();
        return;
        
    }

    // 2. EL ALGORITMO RECURSIVO
    static void ImprimirTemarioRecursivo(Tema temaActual, List<Tema> todosLosTemas, string numeracionJerarquica)
    {
        // Imprimimos el tema actual con su numeración generada en tiempo de ejecución
        Console.WriteLine($"{numeracionJerarquica}. {temaActual.Titulo}");

        // BUSQUEDA EN LA LISTA PLANA: ¿Quiénes tienen como padre al ID del tema actual?
        List<Tema> subTemas = todosLosTemas.Where(t => t.IdTemaPadre == temaActual.IdTema).ToList();

        // CASO BASE IMPLÍCITO: Si la lista 'subTemas' está vacía, el bucle no arranca y la función termina.
        int contadorHijo = 1;
        foreach (Tema hijo in subTemas)
        {
            // Creamos la nueva numeración combinando la anterior (ej: "1" + ".1" = "1.1")
            string nuevaNumeracion = $"{numeracionJerarquica}.{contadorHijo}";
            contadorHijo++;
            // LLAMADA RECURSIVA: Se envía al hijo a procesar sus propios subtemas
            ImprimirTemarioRecursivo(hijo, todosLosTemas, nuevaNumeracion);
            
        }
    }
    
}

class Program
{

    static void Main()
    {
        string opcionSeleccionada = "-1";
        Algoritmos algoritmos = new Algoritmos();


        while(opcionSeleccionada != "0")
        {

            Console.WriteLine("------------------------------------");
            Console.WriteLine("------------------------------------");
            Console.WriteLine("Elige una de las siguientes opciones:");        
            Console.WriteLine("1 - Reservar asiento en una sala o salón");        
            Console.WriteLine("2 - Buscar una matrícula en un arreglo ordenado");        
            Console.WriteLine("3 - Calcular el total de estudiantes en el Tec");        
            Console.WriteLine("4 - Ordenar alumnos por calificación");        
            Console.WriteLine("5 - Detectar alumnos duplicados");                       
            Console.WriteLine("6 - Encontrar grupos de alumnos conocidos"); 
            Console.WriteLine("7 - Ordenar alumnos por calificación (Quick Sort)");   
            Console.WriteLine("8 - Mostrar temario");            
            Console.WriteLine("0 - Terminar");
            Console.WriteLine("------------------------------------");

            opcionSeleccionada = Console.ReadLine();

            switch (opcionSeleccionada)
            {
                case "1": 
                    algoritmos.ConsultarAsiento();
                    break;
                case "2": 
                    algoritmos.BuscarMatricula();
                    break;
                case "3": 
                    algoritmos.CalcularTotal();
                    break;
                case "4": 
                    algoritmos.OrdenarAlumnosPorCalificacion();
                    break;
                case "5": 
                    algoritmos.DetectarAlumnosDuplicados();
                    break;
                case "6": 
                    algoritmos.EncontrarGruposDeAlumnos();
                    break;
                case "7":
                    algoritmos.OrdenarAlumnosPorCalificacionQuickSort();
                    break;
                case "8":
                    algoritmos.ConsultarTemario();
                    break;
                default: break;
            }

            Console.WriteLine("------------------------------------");
            Console.WriteLine("------------------------------------");
            
        }
    }
    
}

/*
• O(1) — Constante: El tiempo o memoria no cambia sin importar el tamaño de los datos (ej. acceder a un elemento por su índice en un arreglo).
• O(log n) — Logarítmica: El problema se reduce a la mitad en cada paso; es muy rápido (ej. búsqueda binaria).
• O(n) — Lineal: El tiempo crece de forma proporcional a la cantidad de datos (ej. recorrer una lista con un bucle for).
• O(n log n) — Linealítmica: Común en algoritmos eficientes de ordenamiento por división y conquista (ej. Merge Sort o Quick Sort).
• O(n²) — Cuadrática: El tiempo crece al cuadrado del tamaño de entrada; suele ocurrir con bucles anidados.
• O(2^n) — Exponencial: El tiempo se duplica con cada elemento nuevo; se vuelve inviable para entradas grandes (ej. resolver recursivamente la serie de Fibonacci sin optimizar).

*/