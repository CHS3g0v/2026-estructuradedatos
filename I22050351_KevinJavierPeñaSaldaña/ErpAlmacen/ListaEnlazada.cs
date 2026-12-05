using System.Collections;

namespace ErpAlmacen;

/// <summary>
/// Lista enlazada simple genérica, implementada a mano.
/// Cada elemento vive en un nodo que apunta al siguiente. Se guarda también el último nodo,
/// así que agregar al final es rápido (no hay que recorrer la lista).
///
///   primero -> [A] -> [B] -> [C] -> null      (último = C)
///
/// Esta clase no escribe nada en la consola: solo almacena y devuelve datos.
/// </summary>
public class ListaEnlazada<T> : IEnumerable<T>
{
    private class Nodo
    {
        public T Valor;
        public Nodo? Siguiente;

        public Nodo(T valor)
        {
            Valor = valor;
        }
    }

    private Nodo? _primero;
    private Nodo? _ultimo;

    /// <summary>Cantidad de elementos de la lista.</summary>
    public int Cantidad { get; private set; }

    /// <summary>Agrega un elemento al final.</summary>
    public void Agregar(T valor)
    {
        Nodo nodo = new Nodo(valor);
        if (_ultimo == null)
        {
            _primero = nodo;
            _ultimo = nodo;
        }
        else
        {
            _ultimo.Siguiente = nodo;
            _ultimo = nodo;
        }
        Cantidad++;
    }

    /// <summary>Agrega un elemento al inicio.</summary>
    public void AgregarAlInicio(T valor)
    {
        Nodo nodo = new Nodo(valor);
        nodo.Siguiente = _primero;
        _primero = nodo;
        if (_ultimo == null)
        {
            _ultimo = nodo;
        }
        Cantidad++;
    }

    /// <summary>Devuelve el elemento de la posición indicada (la primera es la 0).</summary>
    public T Obtener(int indice)
    {
        if (indice < 0 || indice >= Cantidad)
        {
            throw new ArgumentOutOfRangeException(nameof(indice), "La posición está fuera de la lista.");
        }

        Nodo actual = _primero!;
        for (int i = 0; i < indice; i++)
        {
            actual = actual.Siguiente!;
        }
        return actual.Valor;
    }

    /// <summary>Devuelve el primer elemento que cumpla la condición, o el valor por defecto (null) si no hay.</summary>
    public T? Buscar(Predicate<T> condicion)
    {
        Nodo? actual = _primero;
        while (actual != null)
        {
            if (condicion(actual.Valor))
            {
                return actual.Valor;
            }
            actual = actual.Siguiente;
        }
        return default;
    }

    public bool Contiene(Predicate<T> condicion)
    {
        Nodo? actual = _primero;
        while (actual != null)
        {
            if (condicion(actual.Valor))
            {
                return true;
            }
            actual = actual.Siguiente;
        }
        return false;
    }

    /// <summary>Elimina el primer elemento que cumpla la condición. Devuelve true si eliminó alguno.</summary>
    public bool Eliminar(Predicate<T> condicion)
    {
        Nodo? anterior = null;
        Nodo? actual = _primero;

        while (actual != null)
        {
            if (condicion(actual.Valor))
            {
                // "Saltar" el nodo: el anterior pasa a apuntar al siguiente.
                if (anterior == null)
                {
                    _primero = actual.Siguiente;
                }
                else
                {
                    anterior.Siguiente = actual.Siguiente;
                }

                if (actual == _ultimo)
                {
                    _ultimo = anterior;
                }

                Cantidad--;
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }
        return false;
    }

    public void Limpiar()
    {
        _primero = null;
        _ultimo = null;
        Cantidad = 0;
    }

    /// <summary>Permite recorrer la lista con foreach, del primer elemento al último.</summary>
    public IEnumerator<T> GetEnumerator()
    {
        Nodo? actual = _primero;
        while (actual != null)
        {
            yield return actual.Valor;
            actual = actual.Siguiente;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
