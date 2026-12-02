namespace Tarea5_2_BurbujaVsQuicksort
{
    internal static class AlgoritmosOrdenamiento
    {
        public static long OrdenarBurbuja(double[] arreglo)
        {
            long comparaciones = 0; // long en vez de int por si con muchos datos las comparaciones pasan de 2 mil millones
            int n = arreglo.Length;

            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;

                for (int j = 0; j < n - 1 - i; j++) // - i porque los ultimos i elementos ya quedaron acomodados
                {
                    comparaciones++; // cuento cada comparacion entre valores
                    if (arreglo[j] > arreglo[j + 1])
                    {
                        double temp = arreglo[j];
                        arreglo[j] = arreglo[j + 1];
                        arreglo[j + 1] = temp;
                        huboIntercambio = true;
                    }
                }

                if (!huboIntercambio) // si no hubo cambios en toda la pasada, ya quedo ordenado
                {
                    break;
                }
            }

            return comparaciones;
        }

        public static long OrdenarQuicksort(double[] arreglo, int inicio, int fin)
        {
            long comparaciones = 0;

            if (inicio < fin) // caso base de la recursion: cuando inicio >= fin ya no hay rango que partir
            {
                long compParticion = 0;
                // 'out' permite que Particionar devuelva el indice del pivote y ademas llene compParticion
                int indicePivote = Particionar(arreglo, inicio, fin, out compParticion);
                comparaciones += compParticion;

                comparaciones += OrdenarQuicksort(arreglo, inicio, indicePivote - 1); // llamada recursiva lado izquierdo
                comparaciones += OrdenarQuicksort(arreglo, indicePivote + 1, fin); // llamada recursiva lado derecho
            }

            return comparaciones;
        }

        private static int Particionar(double[] arreglo, int inicio, int fin, out long comparaciones)
        {
            comparaciones = 0;

            // pivote en el centro para no caer en peor caso si ya viene ordenado o al reves
            int medio = inicio + (fin - inicio) / 2; // evita desbordamiento en sumas grandes frente a (inicio + fin) / 2
            double pivote = arreglo[medio];

            // mando el pivote al final temporalmente para acomodar los demas alrededor
            double tempPivote = arreglo[medio];
            arreglo[medio] = arreglo[fin];
            arreglo[fin] = tempPivote;

            int i = inicio - 1; // frontera de los elementos menores o iguales al pivote

            for (int j = inicio; j < fin; j++)
            {
                comparaciones++;
                if (arreglo[j] <= pivote)
                {
                    i++;
                    double temp = arreglo[i];
                    arreglo[i] = arreglo[j];
                    arreglo[j] = temp;
                }
            }

            // coloco el pivote en su posicion final correcta
            double tempFinal = arreglo[i + 1];
            arreglo[i + 1] = arreglo[fin];
            arreglo[fin] = tempFinal;

            return i + 1;
        }

        public static bool EstaOrdenadoAscendente(double[] arreglo)
        {
            for (int i = 0; i < arreglo.Length - 1; i++)
            {
                if (arreglo[i] > arreglo[i + 1]) // si alguno es mayor que el que sigue, no esta ordenado
                {
                    return false;
                }
            }

            return true;
        }

        public static bool SonArreglosIguales(double[] a, double[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}