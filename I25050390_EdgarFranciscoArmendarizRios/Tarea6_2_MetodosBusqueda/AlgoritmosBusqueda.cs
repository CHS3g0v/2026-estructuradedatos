




using System;
using System.Collections.Generic;

namespace Tarea6_2_MetodosBusqueda
{
    internal class TablaHashSencilla
    {
        private readonly int _capacidad;
        private readonly List<int>[] _cubetas;

        public int Capacidad => _capacidad;

        public TablaHashSencilla(int capacidad)
        {
            _capacidad = capacidad;
            _cubetas = new List<int>[capacidad];

            for (int i = 0; i < capacidad; i++)
            {
                _cubetas[i] = new List<int>();
            }
        }

        public int FuncionHash(int clave)
        {
            return Math.Abs(clave) % _capacidad;
        }

        public void Insertar(int clave)
        {
            int indice = FuncionHash(clave);
            if (!_cubetas[indice].Contains(clave))
            {
                _cubetas[indice].Add(clave);
            }
        }

        public bool Buscar(int clave, out long comparaciones, out int indiceCubeta, out int elementosEnCubeta)
        {
            comparaciones = 0;
            indiceCubeta = FuncionHash(clave);
            List<int> lista = _cubetas[indiceCubeta];
            elementosEnCubeta = lista.Count;

            for (int i = 0; i < lista.Count; i++)
            {
                comparaciones++;
                if (lista[i] == clave)
                {
                    return true;
                }
            }

            return false;
        }
    }

    internal static class AlgoritmosBusqueda
    {
        public static bool BusquedaSecuencial(int[] datos, int objetivo, out long comparaciones)
        {
            comparaciones = 0;

            for (int i = 0; i < datos.Length; i++)
            {
                comparaciones++;
                if (datos[i] == objetivo)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool BusquedaBinaria(int[] datosOrdenados, int objetivo, out long comparaciones)
        {
            comparaciones = 0;
            int izq = 0;
            int der = datosOrdenados.Length - 1;

            while (izq <= der)
            {
                int medio = izq + (der - izq) / 2;

                comparaciones++;
                if (datosOrdenados[medio] == objetivo)
                {
                    return true;
                }

                comparaciones++;
                if (datosOrdenados[medio] < objetivo)
                {
                    izq = medio + 1;
                }
                else
                {
                    der = medio - 1;
                }
            }

            return false;
        }
    }
}

