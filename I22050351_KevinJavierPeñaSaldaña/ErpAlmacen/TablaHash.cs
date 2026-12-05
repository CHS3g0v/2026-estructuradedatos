using System.Diagnostics.CodeAnalysis;

namespace ErpAlmacen;

/// <summary>
/// Tabla hash sencilla, implementada a mano, con claves de texto (por ejemplo, el código de un producto).
///
/// Cómo funciona:
///  1. Hay un arreglo de "cubetas". Cada cubeta es una lista enlazada.
///  2. Una función hash convierte la clave en un número y, con el residuo de dividir entre la
///     capacidad, se obtiene la cubeta donde va (o donde se busca) esa clave.
///  3. Si dos claves caen en la misma cubeta (colisión), simplemente quedan una tras otra en su lista.
///  4. Si la tabla se llena demasiado (factor de carga mayor a 0.75), se duplica el arreglo y todas
///     las claves se reubican. Así las listas se mantienen cortas y la búsqueda sigue siendo rápida.
///
/// Esta clase no escribe nada en la consola: solo almacena y devuelve datos.
/// </summary>
public class TablaHash<TValor>
{
    private class Par
    {
        public string Clave;
        public TValor Valor;

        public Par(string clave, TValor valor)
        {
            Clave = clave;
            Valor = valor;
        }
    }

    private const double FactorCargaMaximo = 0.75;

    private ListaEnlazada<Par>[] _cubetas;

    public TablaHash(int capacidadInicial = 8)
    {
        if (capacidadInicial < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacidadInicial), "La capacidad debe ser al menos 1.");
        }
        _cubetas = CrearCubetas(capacidadInicial);
    }

    /// <summary>Cantidad de claves guardadas.</summary>
    public int Cantidad { get; private set; }

    /// <summary>Cantidad de cubetas del arreglo.</summary>
    public int Capacidad => _cubetas.Length;

    /// <summary>Qué tan llena está la tabla: claves guardadas / cubetas.</summary>
    public double FactorDeCarga => (double)Cantidad / Capacidad;

    private static ListaEnlazada<Par>[] CrearCubetas(int cantidad)
    {
        ListaEnlazada<Par>[] cubetas = new ListaEnlazada<Par>[cantidad];
        for (int i = 0; i < cantidad; i++)
        {
            cubetas[i] = new ListaEnlazada<Par>();
        }
        return cubetas;
    }

    /// <summary>Función hash (variante de djb2): mezcla los caracteres de la clave en un solo número.</summary>
    private static int CalcularIndice(string clave, int capacidad)
    {
        unchecked
        {
            uint hash = 5381;
            foreach (char caracter in clave)
            {
                hash = hash * 33 + caracter;
            }
            return (int)(hash % (uint)capacidad);
        }
    }

    /// <summary>Guarda el valor con esa clave. Devuelve true si la clave era nueva, false si reemplazó un valor existente.</summary>
    public bool Agregar(string clave, TValor valor)
    {
        ArgumentNullException.ThrowIfNull(clave);

        int indice = CalcularIndice(clave, _cubetas.Length);
        Par? existente = _cubetas[indice].Buscar(p => p.Clave == clave);
        if (existente != null)
        {
            existente.Valor = valor;
            return false;
        }

        _cubetas[indice].Agregar(new Par(clave, valor));
        Cantidad++;

        if (FactorDeCarga > FactorCargaMaximo)
        {
            Redimensionar();
        }
        return true;
    }

    /// <summary>Busca la clave. Devuelve true y el valor si existe.</summary>
    public bool TryObtener(string clave, [MaybeNullWhen(false)] out TValor valor)
    {
        ArgumentNullException.ThrowIfNull(clave);

        int indice = CalcularIndice(clave, _cubetas.Length);
        Par? par = _cubetas[indice].Buscar(p => p.Clave == clave);
        if (par == null)
        {
            valor = default;
            return false;
        }

        valor = par.Valor;
        return true;
    }

    public bool Contiene(string clave)
    {
        return TryObtener(clave, out _);
    }

    /// <summary>Elimina la clave. Devuelve true si existía.</summary>
    public bool Eliminar(string clave)
    {
        ArgumentNullException.ThrowIfNull(clave);

        int indice = CalcularIndice(clave, _cubetas.Length);
        if (_cubetas[indice].Eliminar(p => p.Clave == clave))
        {
            Cantidad--;
            return true;
        }
        return false;
    }

    /// <summary>Duplica la cantidad de cubetas y vuelve a colocar cada clave (el índice depende de la capacidad).</summary>
    private void Redimensionar()
    {
        ListaEnlazada<Par>[] nuevas = CrearCubetas(_cubetas.Length * 2);

        foreach (ListaEnlazada<Par> cubeta in _cubetas)
        {
            foreach (Par par in cubeta)
            {
                int indice = CalcularIndice(par.Clave, nuevas.Length);
                nuevas[indice].Agregar(par);
            }
        }

        _cubetas = nuevas;
    }

    // ----------------------------------------------- Apoyo para probar y explicar

    /// <summary>Cubetas que tienen al menos una clave.</summary>
    public int CubetasUsadas
    {
        get
        {
            int usadas = 0;
            foreach (ListaEnlazada<Par> cubeta in _cubetas)
            {
                if (cubeta.Cantidad > 0) usadas++;
            }
            return usadas;
        }
    }

    /// <summary>Largo de la lista más larga. Si es mayor que 1, hubo colisiones.</summary>
    public int CadenaMasLarga
    {
        get
        {
            int maxima = 0;
            foreach (ListaEnlazada<Par> cubeta in _cubetas)
            {
                if (cubeta.Cantidad > maxima) maxima = cubeta.Cantidad;
            }
            return maxima;
        }
    }

    /// <summary>Una línea de texto por cubeta, por ejemplo "[3] TOR-001 -> CAS-001". Sirve para ver las colisiones.</summary>
    public string[] DescribirCubetas()
    {
        string[] lineas = new string[_cubetas.Length];
        for (int i = 0; i < _cubetas.Length; i++)
        {
            lineas[i] = _cubetas[i].Cantidad == 0
                ? $"[{i}] (vacía)"
                : $"[{i}] " + string.Join(" -> ", _cubetas[i].Select(p => p.Clave));
        }
        return lineas;
    }
}
