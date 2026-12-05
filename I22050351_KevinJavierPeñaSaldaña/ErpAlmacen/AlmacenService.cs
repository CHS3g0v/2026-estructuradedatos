using System.Text.RegularExpressions;

namespace ErpAlmacen;

/// <summary>
/// Lógica del sistema: validaciones, operaciones y estructuras de datos.
/// Usa ConexionBD para todo lo que tenga que ver con SQL Server.
/// Las operaciones devuelven (Exito, Mensaje) para que Program solo tenga que mostrar el resultado.
/// Los errores inesperados de la base de datos se propagan como excepciones.
/// </summary>
public class AlmacenService
{
    // Límites que coinciden con las columnas de BaseDatos.sql.
    private const int MaxCodigo = 30;
    private const int MaxNombre = 100;
    private const int MaxCorreo = 100;
    private const decimal PrecioMaximo = 99999999.99m;
    private const int CantidadMaxima = 1000000;
    private const int ExistenciasMaximas = 100000000;

    private static readonly Regex PatronCorreo = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    private static readonly Regex PatronTelefono = new Regex(@"^[0-9+\-\s()]{7,20}$");

    private readonly ConexionBD _bd;

    // Estructuras que organizan información EN MEMORIA durante la sesión.
    // La fuente permanente de los datos es siempre SQL Server.
    private readonly Queue<Movimiento> _solicitudesPendientes = new Queue<Movimiento>();   // cola: FIFO
    private readonly Stack<Movimiento> _operacionesRecientes = new Stack<Movimiento>();   // pila: LIFO

    /// <summary>Lanza una excepción con mensaje claro si la configuración no es válida.</summary>
    public AlmacenService()
    {
        _bd = new ConexionBD();
    }

    public int UmbralBajoStock => _bd.UmbralBajoStock;

    public (bool Exito, string Mensaje) ProbarConexion()
    {
        return _bd.ProbarConexion();
    }

    // ------------------------------------------------------------ Validaciones

    /// <summary>Devuelve el primer error encontrado, o null si el producto es válido.</summary>
    public static string? ValidarProducto(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Codigo))
            return "El código es obligatorio.";
        if (producto.Codigo.Length > MaxCodigo)
            return $"El código no puede tener más de {MaxCodigo} caracteres.";
        if (string.IsNullOrWhiteSpace(producto.Nombre))
            return "El nombre es obligatorio.";
        if (producto.Nombre.Length > MaxNombre)
            return $"El nombre no puede tener más de {MaxNombre} caracteres.";
        if (producto.Precio < 0)
            return "El precio no puede ser negativo.";
        if (producto.Precio > PrecioMaximo)
            return "El precio es demasiado grande.";
        if (producto.Existencias < 0)
            return "Las existencias no pueden ser negativas.";
        if (producto.Existencias > CantidadMaxima)
            return $"Las existencias no pueden superar {CantidadMaxima:N0} unidades.";
        return null;
    }

    /// <summary>Devuelve el primer error encontrado, o null si el proveedor es válido.</summary>
    public static string? ValidarProveedor(Proveedor proveedor)
    {
        if (string.IsNullOrWhiteSpace(proveedor.Nombre))
            return "El nombre del proveedor es obligatorio.";
        if (proveedor.Nombre.Length > MaxNombre)
            return $"El nombre no puede tener más de {MaxNombre} caracteres.";
        if (string.IsNullOrWhiteSpace(proveedor.Telefono))
            return "El teléfono es obligatorio.";
        if (!PatronTelefono.IsMatch(proveedor.Telefono))
            return "El teléfono no es válido (use de 7 a 20 caracteres: números, espacios, + - o paréntesis).";
        if (string.IsNullOrWhiteSpace(proveedor.Correo))
            return "El correo electrónico es obligatorio.";
        if (proveedor.Correo.Length > MaxCorreo || !PatronCorreo.IsMatch(proveedor.Correo))
            return "El correo electrónico no es válido (ejemplo: ventas@empresa.com).";
        return null;
    }

    private static void NormalizarProducto(Producto producto)
    {
        producto.Codigo = producto.Codigo.Trim().ToUpperInvariant();
        producto.Nombre = producto.Nombre.Trim();
    }

    private static void NormalizarProveedor(Proveedor proveedor)
    {
        proveedor.Nombre = proveedor.Nombre.Trim();
        proveedor.Telefono = proveedor.Telefono.Trim();
        proveedor.Correo = proveedor.Correo.Trim();
    }

    /// <summary>Si el producto tiene proveedor, comprueba que exista.</summary>
    private string? ValidarProveedorAsociado(int? proveedorId)
    {
        if (proveedorId == null)
            return null;

        return _bd.ObtenerProveedorPorId(proveedorId.Value) == null
            ? $"No existe un proveedor con ID {proveedorId}."
            : null;
    }

    // --------------------------------------------------------------- Productos

    public (bool Exito, string Mensaje) RegistrarProducto(Producto producto)
    {
        NormalizarProducto(producto);
        string? error = ValidarProducto(producto);
        if (error != null)
            return (false, error);
        producto.Precio = Math.Round(producto.Precio, 2);

        if (_bd.ExisteCodigo(producto.Codigo))
            return (false, $"Ya existe un producto con el código '{producto.Codigo}'.");

        error = ValidarProveedorAsociado(producto.ProveedorId);
        if (error != null)
            return (false, error);

        producto.Id = _bd.InsertarProducto(producto);
        return (true, $"Producto registrado correctamente con ID {producto.Id}.");
    }

    public List<Producto> ObtenerProductos()
    {
        return _bd.ObtenerProductos();
    }

    /// <summary>Busca primero por código y, si no hay coincidencia y el texto es un número, por ID.</summary>
    public Producto? BuscarProducto(string texto)
    {
        texto = texto.Trim();
        if (texto.Length == 0)
            return null;

        Producto? producto = _bd.ObtenerProductoPorCodigo(texto.ToUpperInvariant());
        if (producto == null && int.TryParse(texto, out int id))
        {
            producto = _bd.ObtenerProductoPorId(id);
        }
        return producto;
    }

    /// <summary>Modifica código, nombre, precio y proveedor. Las existencias no se tocan.</summary>
    public (bool Exito, string Mensaje) ModificarProducto(Producto producto)
    {
        NormalizarProducto(producto);
        string? error = ValidarProducto(producto);
        if (error != null)
            return (false, error);
        producto.Precio = Math.Round(producto.Precio, 2);

        if (_bd.ObtenerProductoPorId(producto.Id) == null)
            return (false, $"No existe un producto con ID {producto.Id}.");

        if (_bd.ExisteCodigo(producto.Codigo, producto.Id))
            return (false, $"Ya existe otro producto con el código '{producto.Codigo}'.");

        error = ValidarProveedorAsociado(producto.ProveedorId);
        if (error != null)
            return (false, error);

        return _bd.ActualizarProducto(producto)
            ? (true, "Producto actualizado correctamente.")
            : (false, "No se pudo actualizar el producto.");
    }

    public (bool Exito, string Mensaje) EliminarProducto(int id)
    {
        if (_bd.ObtenerProductoPorId(id) == null)
            return (false, $"No existe un producto con ID {id}.");

        int movimientos = _bd.ContarMovimientosDeProducto(id);
        if (movimientos > 0)
        {
            return (false, $"No se puede eliminar: el producto tiene {movimientos} movimiento(s) en el historial, " +
                           "que debe conservarse.");
        }

        return _bd.EliminarProducto(id)
            ? (true, "Producto eliminado correctamente.")
            : (false, "No se pudo eliminar el producto.");
    }

    // ------------------------------------------------------------- Proveedores

    public (bool Exito, string Mensaje) RegistrarProveedor(Proveedor proveedor)
    {
        NormalizarProveedor(proveedor);
        string? error = ValidarProveedor(proveedor);
        if (error != null)
            return (false, error);

        proveedor.Id = _bd.InsertarProveedor(proveedor);
        return (true, $"Proveedor registrado correctamente con ID {proveedor.Id}.");
    }

    public List<Proveedor> ObtenerProveedores()
    {
        return _bd.ObtenerProveedores();
    }

    public Proveedor? BuscarProveedor(int id)
    {
        return _bd.ObtenerProveedorPorId(id);
    }

    public (bool Exito, string Mensaje) ModificarProveedor(Proveedor proveedor)
    {
        NormalizarProveedor(proveedor);
        string? error = ValidarProveedor(proveedor);
        if (error != null)
            return (false, error);

        if (_bd.ObtenerProveedorPorId(proveedor.Id) == null)
            return (false, $"No existe un proveedor con ID {proveedor.Id}.");

        return _bd.ActualizarProveedor(proveedor)
            ? (true, "Proveedor actualizado correctamente.")
            : (false, "No se pudo actualizar el proveedor.");
    }

    public (bool Exito, string Mensaje) EliminarProveedor(int id)
    {
        if (_bd.ObtenerProveedorPorId(id) == null)
            return (false, $"No existe un proveedor con ID {id}.");

        int productos = _bd.ContarProductosDeProveedor(id);
        if (productos > 0)
        {
            return (false, $"No se puede eliminar: el proveedor tiene {productos} producto(s) asociado(s). " +
                           "Cambie o quite el proveedor de esos productos primero.");
        }

        return _bd.EliminarProveedor(id)
            ? (true, "Proveedor eliminado correctamente.")
            : (false, "No se pudo eliminar el proveedor.");
    }

    // -------------------------------------------------------------- Inventario

    /// <summary>Devuelve un error si la cantidad de un movimiento no es válida, o null si es correcta.</summary>
    public static string? ValidarCantidad(int cantidad)
    {
        if (cantidad <= 0)
            return "La cantidad debe ser mayor que cero.";
        if (cantidad > CantidadMaxima)
            return $"La cantidad no puede superar {CantidadMaxima:N0} unidades por movimiento.";
        return null;
    }

    public (bool Exito, string Mensaje) RegistrarEntrada(int productoId, int cantidad)
    {
        return RegistrarMovimiento(productoId, Movimiento.Entrada, cantidad);
    }

    public (bool Exito, string Mensaje) RegistrarSalida(int productoId, int cantidad)
    {
        return RegistrarMovimiento(productoId, Movimiento.Salida, cantidad);
    }

    private (bool Exito, string Mensaje) RegistrarMovimiento(int productoId, string tipo, int cantidad)
    {
        string? error = ValidarCantidad(cantidad);
        if (error != null)
            return (false, error);

        Producto? producto = _bd.ObtenerProductoPorId(productoId);
        if (producto == null)
            return (false, $"No existe un producto con ID {productoId}.");

        bool esSalida = tipo == Movimiento.Salida;
        if (esSalida && cantidad > producto.Existencias)
        {
            return (false, $"Stock insuficiente: '{producto.Codigo}' tiene {producto.Existencias} unidad(es) " +
                           $"y se intentan retirar {cantidad}.");
        }
        if (!esSalida && (long)producto.Existencias + cantidad > ExistenciasMaximas)
        {
            return (false, $"La entrada superaría el máximo de existencias permitido ({ExistenciasMaximas:N0}).");
        }

        // Actualiza las existencias y guarda el movimiento en una sola transacción.
        int? existenciasNuevas = _bd.RegistrarMovimiento(productoId, tipo, cantidad);
        if (existenciasNuevas == null)
        {
            return (false, esSalida
                ? "No se pudo registrar la salida: las existencias cambiaron y ya no alcanzan. Consulte el stock e intente de nuevo."
                : "No se pudo registrar la entrada: el producto ya no existe.");
        }

        // Pila de la sesión: la operación más reciente queda arriba.
        _operacionesRecientes.Push(new Movimiento
        {
            ProductoId = producto.Id,
            Tipo = tipo,
            Cantidad = cantidad,
            CodigoProducto = producto.Codigo,
            NombreProducto = producto.Nombre,
            Fecha = DateTime.Now
        });

        string accion = esSalida ? "Salida" : "Entrada";
        return (true, $"{accion} registrada: {cantidad} unidad(es) de '{producto.Codigo}'. " +
                      $"Existencias actuales: {existenciasNuevas}.");
    }

    /// <summary>Clasifica las existencias usando el umbral de bajo stock configurado.</summary>
    public string EstadoStock(int existencias)
    {
        if (existencias <= 0)
            return "Sin existencias";
        if (existencias <= UmbralBajoStock)
            return "Bajo stock";
        return "Normal";
    }

    // --------------------------------------------------------------- Historial

    public List<Movimiento> ObtenerMovimientos()
    {
        return _bd.ObtenerMovimientos();
    }

    public List<Movimiento> ObtenerMovimientosDeProducto(int productoId)
    {
        return _bd.ObtenerMovimientosDeProducto(productoId);
    }

    // ----------------------------------------------- Solicitudes pendientes (cola)

    /// <summary>
    /// Agrega una solicitud de entrada o salida al final de la cola. No modifica el inventario:
    /// solo se aplica cuando se procesa. La cola vive en memoria y se pierde al cerrar el programa.
    /// </summary>
    public (bool Exito, string Mensaje) AgregarSolicitud(int productoId, string tipo, int cantidad)
    {
        if (tipo != Movimiento.Entrada && tipo != Movimiento.Salida)
            return (false, "El tipo de solicitud no es válido.");

        string? error = ValidarCantidad(cantidad);
        if (error != null)
            return (false, error);

        Producto? producto = _bd.ObtenerProductoPorId(productoId);
        if (producto == null)
            return (false, $"No existe un producto con ID {productoId}.");

        _solicitudesPendientes.Enqueue(new Movimiento
        {
            ProductoId = producto.Id,
            Tipo = tipo,
            Cantidad = cantidad,
            CodigoProducto = producto.Codigo,
            NombreProducto = producto.Nombre,
            Fecha = DateTime.Now
        });

        return (true, $"Solicitud agregada a la cola (posición {_solicitudesPendientes.Count}). " +
                      "Las existencias se verificarán al procesarla.");
    }

    /// <summary>
    /// Procesa la solicitud que lleva más tiempo esperando (FIFO). Si el movimiento no se puede
    /// aplicar (por ejemplo, stock insuficiente) la solicitud se rechaza y sale de la cola.
    /// Si ocurre un error de base de datos, la solicitud permanece en la cola.
    /// </summary>
    public (bool Exito, string Mensaje) ProcesarSiguienteSolicitud()
    {
        if (_solicitudesPendientes.Count == 0)
            return (false, "No hay solicitudes pendientes.");

        Movimiento solicitud = _solicitudesPendientes.Peek();
        var resultado = RegistrarMovimiento(solicitud.ProductoId, solicitud.Tipo, solicitud.Cantidad);
        _solicitudesPendientes.Dequeue();

        return resultado.Exito
            ? (true, $"Solicitud procesada. {resultado.Mensaje}")
            : (false, $"Solicitud rechazada y retirada de la cola. {resultado.Mensaje}");
    }

    /// <summary>Solicitudes pendientes, de la más antigua (la próxima en procesarse) a la más reciente.</summary>
    public List<Movimiento> ObtenerSolicitudesPendientes()
    {
        return _solicitudesPendientes.ToList();
    }

    /// <summary>Operaciones de inventario de esta sesión, de la más reciente a la más antigua.</summary>
    public List<Movimiento> ObtenerOperacionesRecientes()
    {
        return _operacionesRecientes.ToList();
    }

    // ---------------------------------------------------------------- Reportes

    /// <summary>Bajo stock: de 1 unidad hasta el umbral configurado (los de 0 tienen su propio reporte).</summary>
    public List<Producto> ObtenerProductosConBajoStock()
    {
        return _bd.ObtenerProductosPorExistencias(1, UmbralBajoStock);
    }

    public List<Producto> ObtenerProductosSinExistencias()
    {
        return _bd.ObtenerProductosPorExistencias(0, 0);
    }

    public int ContarProductos()
    {
        return _bd.ContarProductos();
    }

    /// <summary>
    /// Resumen de entradas y salidas. Trae los productos y los movimientos de SQL Server y los
    /// procesa en memoria: los movimientos se organizan en una lista enlazada y se van acumulando,
    /// por código de producto, en una tabla hash (búsqueda directa por código).
    /// </summary>
    public (int NumEntradas, long UnidadesEntradas, int NumSalidas, long UnidadesSalidas, List<ResumenProducto> PorProducto)
        ObtenerResumenMovimientos()
    {
        List<Producto> productos = _bd.ObtenerProductos();
        List<Movimiento> movimientos = _bd.ObtenerMovimientos();

        // Tabla hash: código -> fila del resumen. La lista "filas" conserva el orden de los productos.
        TablaHash<ResumenProducto> indice = new TablaHash<ResumenProducto>();
        List<ResumenProducto> filas = new List<ResumenProducto>();
        foreach (Producto producto in productos)
        {
            ResumenProducto fila = new ResumenProducto
            {
                Codigo = producto.Codigo,
                Nombre = producto.Nombre,
                Existencias = producto.Existencias
            };
            indice.Agregar(producto.Codigo, fila);
            filas.Add(fila);
        }

        // Lista enlazada: los movimientos consultados, en memoria.
        ListaEnlazada<Movimiento> historial = new ListaEnlazada<Movimiento>();
        foreach (Movimiento movimiento in movimientos)
        {
            historial.Agregar(movimiento);
        }

        int numEntradas = 0, numSalidas = 0;
        long unidadesEntradas = 0, unidadesSalidas = 0;

        foreach (Movimiento movimiento in historial)
        {
            bool esEntrada = movimiento.Tipo == Movimiento.Entrada;
            if (esEntrada)
            {
                numEntradas++;
                unidadesEntradas += movimiento.Cantidad;
            }
            else
            {
                numSalidas++;
                unidadesSalidas += movimiento.Cantidad;
            }

            // Los totales generales no dependen de la tabla hash. Solo el detalle por producto:
            // si el producto no está (se creó justo entre las dos consultas), su fila no aparece.
            if (indice.TryObtener(movimiento.CodigoProducto, out ResumenProducto? resumen))
            {
                if (esEntrada) resumen.Entradas += movimiento.Cantidad;
                else resumen.Salidas += movimiento.Cantidad;
            }
        }

        return (numEntradas, unidadesEntradas, numSalidas, unidadesSalidas, filas);
    }
}

/// <summary>Una fila del resumen de movimientos: lo que entró y salió de un producto.</summary>
public class ResumenProducto
{
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public long Entradas { get; set; }
    public long Salidas { get; set; }
    public int Existencias { get; set; }

    /// <summary>Entradas menos salidas. Si el historial está completo, coincide con las existencias.</summary>
    public long Saldo => Entradas - Salidas;
}
