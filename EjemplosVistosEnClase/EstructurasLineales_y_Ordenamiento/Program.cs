using System;

class Nodo
{
    public string Destino;
    public Nodo? Siguiente;

    public Nodo(string destino)
    {
        Destino = destino;
        Siguiente = null;
    }
}

public class Algoritmos
{

    public void Pilas()
    {
        Console.WriteLine("\n--- Pilas ---");
        /*
        Puede representarse mediante un arreglo o mediante nodos enlazados.
        En ambos casos se identifica el tope, donde se agrega y se retira. 
        */

        Stack<char> texto = new Stack<char>();

        /*Operaciones básicas:
        Push() - Agrega al tope
        Pop() - Retira y devuelve el elemento del tope
        Peek() - Devuelve el elemento del tope sin retirarlo
        Count - Indica cuántos elementos existen
        Count == 0 - Comprobar si está vacía        
        */

        texto.Push('H');
        Console.WriteLine(string.Join("",texto.Reverse()));
        texto.Push('o');
        Console.WriteLine(string.Join("",texto.Reverse()));
        texto.Push('l');
        Console.WriteLine(string.Join("",texto.Reverse()));
        texto.Push('a');
        Console.WriteLine(string.Join("",texto.Reverse()));
        texto.Push(' ');
        Console.WriteLine(string.Join("",texto.Reverse()));
        texto.Push('m');
        Console.WriteLine(string.Join("",texto.Reverse()));
        texto.Push('u');
        Console.WriteLine(string.Join("",texto.Reverse()));
        texto.Push('n');
        Console.WriteLine(string.Join("",texto.Reverse()));
        texto.Push('d');
        Console.WriteLine(string.Join("",texto.Reverse()));
        texto.Push('o');
        Console.WriteLine(string.Join("",texto.Reverse()));

        char elementoRetirado = texto.Pop();
        Console.WriteLine($"El elemento retirado es: {elementoRetirado}");
        Console.WriteLine(string.Join("",texto.Reverse()));

        elementoRetirado = texto.Pop();
        Console.WriteLine($"El elemento retirado es: {elementoRetirado}");
        Console.WriteLine(string.Join("",texto.Reverse()));

        //¿Cuántos elementos quedan en la pila?

        // --------------------------------------------------------------------------------------

        // Historial de acciones
        
        Stack<string> historialAcciones = new Stack<string>();

        try{
            string elementoObtenio = historialAcciones.Pop();
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
    public void Colas()
    {
        Console.WriteLine("\n--- Colas ---");
        /*
        Una cola simple sigue la regla FIFO: el primero en entrar es el primero en salir.
        Ejemplo: personas esperando atención en una ventanilla. 
        */

        Queue<string> solicitudes = new Queue<string>();

        /*Operaciones básicas:
        Enqueue() - Agrega al final
        Dequeue() - Retira y devuelve el primero
        Peek() - Devuelve el primero sin retirarlo
        Count - Indica cuántos elementos existen
        Count == 0 - Detecta si hay elementos        
        */

        solicitudes.Enqueue("Revisar proyector del aula 1");
        solicitudes.Enqueue("Reparar teclado del laboratorio 2 - PC 18");
        solicitudes.Enqueue("Revisar conexión de Internet - Edificio 1");

        //¿Cuántas solicitudes pendientes existen?
        int NumeroSolicitudes = solicitudes.Count;
        Console.WriteLine("existen: " + NumeroSolicitudes.ToString());

        //Si hay solicitudes pendientes, atiende la primera
        if(NumeroSolicitudes!= 0)
        {
            solicitudes.Dequeue();

            
        }
                
        
       

        //¿Cuántas solicitudes pendientes existen ahora?
          NumeroSolicitudes = solicitudes.Count;
           Console.WriteLine("existen: " + NumeroSolicitudes.ToString());


        //¿Cuál es la siguiente?
        string Siguiente = solicitudes.Peek();
        Console.WriteLine("El siguiente es: " + Siguiente);


        

        /*
        --Tarea 1: 
        ---Programar un ejemplo de cola circular.
        ---Describir sus características
        ---Mencionar ejemplos de aplicación real (al menos 3)

        --Tarea 2: 
        ---Programar un ejemplo de bicola o cola de doble extremo.
        ---Describir sus características
        ---Mencionar ejemplos de aplicación real (al menos 3)
        */






    }
    public void Listas()
    {
        Console.WriteLine("\n--- ListasSimplementeEnlazadas ---");
        /*
        En una lista simplemente enlazada, cada nodo contiene un dato y una referencia al siguiente. 
        El último apunta a null, lo que indica el final.
        Ejemplos: Listas de reproducción de música, visualizadores de documentos, visor de diapositivas
        
        */


        // 1. Crear las estaciones.
        // Todavía no están conectadas.
        Nodo estacion1 = new Nodo("Papelería");
        Nodo estacion2 = new Nodo("Escuela");
        Nodo estacion3 = new Nodo("Biblioteca");

        // 2. Conectar cada parada con la siguiente.
        estacion1.Siguiente = estacion2;
        estacion2.Siguiente = estacion3;

        // 3. Indicar dónde comienza la ruta.
        Nodo inicioRuta = estacion3;

        // 4. Recorrer la ruta.
        Nodo? paradaActual = inicioRuta;

        while (paradaActual != null)
        {
            Console.WriteLine("Entregar en: " + paradaActual.Destino);

            paradaActual = paradaActual.Siguiente;
        }


        /*
        --Tarea 3: 
        ---Programar un ejemplo de lista doblemente enlazada.
        ---Describir sus características
        ---Mencionar ejemplos de aplicación real (al menos 3)

        --Tarea 4: 
        ---Programar un ejemplo de lista circular.
        ---Describir sus características
        ---Mencionar ejemplos de aplicación real (al menos 3)

        --Tarea 5: 
        ---Programar un ejemplo de lista circular doble.
        ---Describir sus características
        ---Mencionar ejemplos de aplicación real (al menos 3)
        */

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
            Console.WriteLine("---");
            Console.WriteLine("------------------------------------");
            Console.WriteLine("Elige una de las siguientes opciones:");        
            Console.WriteLine("1 - Pilas - ");        
            Console.WriteLine("2 - Colas - ");        
            Console.WriteLine("3 - Listas - ");            
            Console.WriteLine("0 - Terminar");
            Console.WriteLine("------------------------------------");
            Console.WriteLine("---");
            Console.WriteLine("------------------------------------");

            opcionSeleccionada = Console.ReadLine();

            switch (opcionSeleccionada)
            {
                case "1": 
                    algoritmos.Pilas();
                    break;
                case "2": 
                    algoritmos.Colas();
                    break;
                case "3": 
                    algoritmos.Listas();
                    break;
                default: break;
            }

            Console.WriteLine("------------------------------------");
            Console.WriteLine("------------------------------------");
            
        }
    }
    
}

/*
--Tarea 1: 
---Programar un ejemplo de cola circular.
---Describir sus características
---Mencionar ejemplos de aplicación real (al menos 3)

--Tarea 2: 
---Programar un ejemplo de bicola o cola de doble extremo.
---Describir sus características
---Mencionar ejemplos de aplicación real (al menos 3)

--Tarea 3: 
---Programar un ejemplo de lista doblemente enlazada.
---Describir sus características
---Mencionar ejemplos de aplicación real (al menos 3)

--Tarea 4: 
---Programar un ejemplo de lista circular.
---Describir sus características
---Mencionar ejemplos de aplicación real (al menos 3)

--Tarea 5: 
---Programar un ejemplo de lista circular doble.
---Describir sus características
---Mencionar ejemplos de aplicación real (al menos 3)
*/
