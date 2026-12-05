using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace ErpAlmacen;

/// <summary>
/// Conexión a SQL Server. Lee la configuración de appsettings.json y centraliza
/// el acceso a la base de datos (ADO.NET). Todas las consultas que reciban datos
/// del usuario deben usar parámetros (@nombre), nunca concatenar texto.
/// </summary>
public class ConexionBD
{
    private const int UmbralPorDefecto = 5;

    private readonly string _cadenaConexion;

    /// <summary>Cantidad de unidades igual o menor a la cual un producto se considera de bajo stock.</summary>
    public int UmbralBajoStock { get; }

    public string Servidor { get; }
    public string NombreBD { get; }

    /// <summary>Lanza una excepción con mensaje claro si la configuración falta o es inválida.</summary>
    public ConexionBD(string archivoConfiguracion = "appsettings.json")
    {
        string ruta = Path.Combine(AppContext.BaseDirectory, archivoConfiguracion);
        if (!File.Exists(ruta))
        {
            throw new FileNotFoundException(
                $"No se encontró el archivo de configuración '{archivoConfiguracion}' junto al programa.");
        }

        try
        {
            using JsonDocument documento = JsonDocument.Parse(File.ReadAllText(ruta));
            JsonElement raiz = documento.RootElement;

            string cadena = "";
            if (raiz.TryGetProperty("ConnectionStrings", out JsonElement cadenas)
                && cadenas.TryGetProperty("AlmacenBD", out JsonElement valor))
            {
                cadena = valor.GetString() ?? "";
            }

            if (string.IsNullOrWhiteSpace(cadena))
            {
                throw new InvalidOperationException(
                    $"Falta la cadena de conexión 'ConnectionStrings:AlmacenBD' en '{archivoConfiguracion}'.");
            }

            int umbral = UmbralPorDefecto;
            if (raiz.TryGetProperty("Inventario", out JsonElement inventario)
                && inventario.TryGetProperty("UmbralBajoStock", out JsonElement valorUmbral)
                && valorUmbral.TryGetInt32(out int numero)
                && numero >= 0)
            {
                umbral = numero;
            }

            // El constructor valida el formato de la cadena y permite mostrar servidor y base sin la contraseña.
            SqlConnectionStringBuilder detalle;
            try
            {
                detalle = new SqlConnectionStringBuilder(cadena);
            }
            catch (ArgumentException ex)
            {
                throw new InvalidOperationException(
                    $"La cadena de conexión de '{archivoConfiguracion}' no es válida: {ex.Message}");
            }

            _cadenaConexion = cadena;
            UmbralBajoStock = umbral;
            Servidor = detalle.DataSource;
            NombreBD = detalle.InitialCatalog;
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                $"El archivo '{archivoConfiguracion}' no tiene un formato JSON válido: {ex.Message}");
        }
    }

    /// <summary>Intenta abrir la conexión. Nunca lanza excepciones: devuelve el resultado y un mensaje.</summary>
    public (bool Exito, string Mensaje) ProbarConexion()
    {
        try
        {
            using SqlConnection conexion = new SqlConnection(_cadenaConexion);
            conexion.Open();

            using SqlCommand comando = new SqlCommand("SELECT DB_NAME();", conexion);
            object? baseActual = comando.ExecuteScalar();

            return (true, $"Conexión exitosa a la base de datos '{baseActual}' en el servidor '{Servidor}'.");
        }
        catch (SqlException ex)
        {
            return (false, TraducirError(ex));
        }
        catch (Exception ex)
        {
            return (false, $"Error inesperado al conectar: {ex.Message}");
        }
    }

    // ------------------------------------------------------------ Acceso común

    /// <summary>Abre una conexión nueva. Quien la reciba debe liberarla con "using".</summary>
    private SqlConnection AbrirConexion()
    {
        SqlConnection conexion = new SqlConnection(_cadenaConexion);
        try
        {
            conexion.Open();
        }
        catch
        {
            conexion.Dispose();
            throw;
        }
        return conexion;
    }

    // ---------------------------------------------------------- Proveedores
    // Los valores que vienen del usuario siempre viajan como parámetros (@nombre),
    // nunca se concatenan dentro del texto SQL.

    private const string SelectProveedores = "SELECT Id, Nombre, Telefono, Correo FROM Proveedores ";

    private static Proveedor LeerProveedor(SqlDataReader lector)
    {
        return new Proveedor
        {
            Id = lector.GetInt32(0),
            Nombre = lector.GetString(1),
            Telefono = lector.GetString(2),
            Correo = lector.GetString(3)
        };
    }

    public List<Proveedor> ObtenerProveedores()
    {
        List<Proveedor> lista = new List<Proveedor>();

        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(SelectProveedores + "ORDER BY Id;", conexion);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lista.Add(LeerProveedor(lector));
        }
        return lista;
    }

    public Proveedor? ObtenerProveedorPorId(int id)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(SelectProveedores + "WHERE Id = @id;", conexion);
        comando.Parameters.AddWithValue("@id", id);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? LeerProveedor(lector) : null;
    }

    /// <summary>Inserta el proveedor y devuelve el Id que le asignó SQL Server.</summary>
    public int InsertarProveedor(Proveedor proveedor)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(
            "INSERT INTO Proveedores (Nombre, Telefono, Correo) " +
            "OUTPUT INSERTED.Id VALUES (@nombre, @telefono, @correo);", conexion);
        comando.Parameters.AddWithValue("@nombre", proveedor.Nombre);
        comando.Parameters.AddWithValue("@telefono", proveedor.Telefono);
        comando.Parameters.AddWithValue("@correo", proveedor.Correo);
        return Convert.ToInt32(comando.ExecuteScalar());
    }

    /// <summary>Devuelve true si se actualizó una fila.</summary>
    public bool ActualizarProveedor(Proveedor proveedor)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(
            "UPDATE Proveedores SET Nombre = @nombre, Telefono = @telefono, Correo = @correo WHERE Id = @id;", conexion);
        comando.Parameters.AddWithValue("@nombre", proveedor.Nombre);
        comando.Parameters.AddWithValue("@telefono", proveedor.Telefono);
        comando.Parameters.AddWithValue("@correo", proveedor.Correo);
        comando.Parameters.AddWithValue("@id", proveedor.Id);
        return comando.ExecuteNonQuery() > 0;
    }

    public bool EliminarProveedor(int id)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand("DELETE FROM Proveedores WHERE Id = @id;", conexion);
        comando.Parameters.AddWithValue("@id", id);
        return comando.ExecuteNonQuery() > 0;
    }

    public int ContarProductosDeProveedor(int proveedorId)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(
            "SELECT COUNT(*) FROM Productos WHERE ProveedorId = @id;", conexion);
        comando.Parameters.AddWithValue("@id", proveedorId);
        return Convert.ToInt32(comando.ExecuteScalar());
    }

    // ------------------------------------------------------------ Productos

    private const string SelectProductos =
        "SELECT p.Id, p.Codigo, p.Nombre, p.Precio, p.Existencias, p.ProveedorId, pr.Nombre " +
        "FROM Productos p LEFT JOIN Proveedores pr ON pr.Id = p.ProveedorId ";

    private static Producto LeerProducto(SqlDataReader lector)
    {
        return new Producto
        {
            Id = lector.GetInt32(0),
            Codigo = lector.GetString(1),
            Nombre = lector.GetString(2),
            Precio = lector.GetDecimal(3),
            Existencias = lector.GetInt32(4),
            ProveedorId = lector.IsDBNull(5) ? null : lector.GetInt32(5),
            ProveedorNombre = lector.IsDBNull(6) ? null : lector.GetString(6)
        };
    }

    public List<Producto> ObtenerProductos()
    {
        List<Producto> lista = new List<Producto>();

        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(SelectProductos + "ORDER BY p.Id;", conexion);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lista.Add(LeerProducto(lector));
        }
        return lista;
    }

    public Producto? ObtenerProductoPorId(int id)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(SelectProductos + "WHERE p.Id = @id;", conexion);
        comando.Parameters.AddWithValue("@id", id);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? LeerProducto(lector) : null;
    }

    public Producto? ObtenerProductoPorCodigo(string codigo)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(SelectProductos + "WHERE p.Codigo = @codigo;", conexion);
        comando.Parameters.AddWithValue("@codigo", codigo);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? LeerProducto(lector) : null;
    }

    /// <summary>Indica si ya hay otro producto con ese código (se puede excluir un Id al modificar).</summary>
    public bool ExisteCodigo(string codigo, int idExcluido = 0)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(
            "SELECT COUNT(*) FROM Productos WHERE Codigo = @codigo AND Id <> @idExcluido;", conexion);
        comando.Parameters.AddWithValue("@codigo", codigo);
        comando.Parameters.AddWithValue("@idExcluido", idExcluido);
        return Convert.ToInt32(comando.ExecuteScalar()) > 0;
    }

    /// <summary>
    /// Inserta el producto y devuelve su Id. Si tiene existencias iniciales, registra también
    /// una ENTRADA en el historial, dentro de la misma transacción, para que el historial
    /// siempre cuadre con las existencias.
    /// </summary>
    public int InsertarProducto(Producto producto)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlTransaction transaccion = conexion.BeginTransaction();
        try
        {
            int idNuevo;
            using (SqlCommand comando = new SqlCommand(
                "INSERT INTO Productos (Codigo, Nombre, Precio, Existencias, ProveedorId) " +
                "OUTPUT INSERTED.Id VALUES (@codigo, @nombre, @precio, @existencias, @proveedorId);",
                conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@codigo", producto.Codigo);
                comando.Parameters.AddWithValue("@nombre", producto.Nombre);
                comando.Parameters.AddWithValue("@precio", producto.Precio);
                comando.Parameters.AddWithValue("@existencias", producto.Existencias);
                comando.Parameters.AddWithValue("@proveedorId", (object?)producto.ProveedorId ?? DBNull.Value);
                idNuevo = Convert.ToInt32(comando.ExecuteScalar());
            }

            if (producto.Existencias > 0)
            {
                using (SqlCommand comando = new SqlCommand(
                    "INSERT INTO Movimientos (ProductoId, Tipo, Cantidad) VALUES (@productoId, @tipo, @cantidad);",
                    conexion, transaccion))
                {
                    comando.Parameters.AddWithValue("@productoId", idNuevo);
                    comando.Parameters.AddWithValue("@tipo", Movimiento.Entrada);
                    comando.Parameters.AddWithValue("@cantidad", producto.Existencias);
                    comando.ExecuteNonQuery();
                }
            }

            transaccion.Commit();
            return idNuevo;
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Actualiza código, nombre, precio y proveedor. Las existencias NO se modifican aquí:
    /// solo cambian con entradas y salidas, para conservar el historial.
    /// </summary>
    public bool ActualizarProducto(Producto producto)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(
            "UPDATE Productos SET Codigo = @codigo, Nombre = @nombre, Precio = @precio, ProveedorId = @proveedorId " +
            "WHERE Id = @id;", conexion);
        comando.Parameters.AddWithValue("@codigo", producto.Codigo);
        comando.Parameters.AddWithValue("@nombre", producto.Nombre);
        comando.Parameters.AddWithValue("@precio", producto.Precio);
        comando.Parameters.AddWithValue("@proveedorId", (object?)producto.ProveedorId ?? DBNull.Value);
        comando.Parameters.AddWithValue("@id", producto.Id);
        return comando.ExecuteNonQuery() > 0;
    }

    public bool EliminarProducto(int id)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand("DELETE FROM Productos WHERE Id = @id;", conexion);
        comando.Parameters.AddWithValue("@id", id);
        return comando.ExecuteNonQuery() > 0;
    }

    public int ContarMovimientosDeProducto(int productoId)
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(
            "SELECT COUNT(*) FROM Movimientos WHERE ProductoId = @id;", conexion);
        comando.Parameters.AddWithValue("@id", productoId);
        return Convert.ToInt32(comando.ExecuteScalar());
    }

    // -------------------------------------------------------------- Reportes

    /// <summary>Productos cuyas existencias están entre el mínimo y el máximo (ambos incluidos).</summary>
    public List<Producto> ObtenerProductosPorExistencias(int minimo, int maximo)
    {
        List<Producto> lista = new List<Producto>();

        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(
            SelectProductos + "WHERE p.Existencias BETWEEN @minimo AND @maximo ORDER BY p.Existencias, p.Id;", conexion);
        comando.Parameters.AddWithValue("@minimo", minimo);
        comando.Parameters.AddWithValue("@maximo", maximo);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lista.Add(LeerProducto(lector));
        }
        return lista;
    }

    public int ContarProductos()
    {
        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand("SELECT COUNT(*) FROM Productos;", conexion);
        return Convert.ToInt32(comando.ExecuteScalar());
    }

    // ------------------------------------------------------------ Movimientos

    private const string SelectMovimientos =
        "SELECT m.Id, m.ProductoId, p.Codigo, p.Nombre, m.Tipo, m.Cantidad, m.Fecha " +
        "FROM Movimientos m JOIN Productos p ON p.Id = m.ProductoId ";

    private static Movimiento LeerMovimiento(SqlDataReader lector)
    {
        return new Movimiento
        {
            Id = lector.GetInt32(0),
            ProductoId = lector.GetInt32(1),
            CodigoProducto = lector.GetString(2),
            NombreProducto = lector.GetString(3),
            Tipo = lector.GetString(4),
            Cantidad = lector.GetInt32(5),
            Fecha = lector.GetDateTime(6)
        };
    }

    /// <summary>Todos los movimientos, del más reciente al más antiguo.</summary>
    public List<Movimiento> ObtenerMovimientos()
    {
        List<Movimiento> lista = new List<Movimiento>();

        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(
            SelectMovimientos + "ORDER BY m.Fecha DESC, m.Id DESC;", conexion);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lista.Add(LeerMovimiento(lector));
        }
        return lista;
    }

    public List<Movimiento> ObtenerMovimientosDeProducto(int productoId)
    {
        List<Movimiento> lista = new List<Movimiento>();

        using SqlConnection conexion = AbrirConexion();
        using SqlCommand comando = new SqlCommand(
            SelectMovimientos + "WHERE m.ProductoId = @id ORDER BY m.Fecha DESC, m.Id DESC;", conexion);
        comando.Parameters.AddWithValue("@id", productoId);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lista.Add(LeerMovimiento(lector));
        }
        return lista;
    }

    /// <summary>
    /// Registra una entrada o una salida. Actualiza las existencias y guarda el movimiento
    /// dentro de UNA transacción: o se hacen las dos cosas o no se hace ninguna.
    /// Devuelve las existencias resultantes, o null si no se pudo actualizar el producto
    /// (no existe, o en una salida ya no alcanzan las existencias).
    /// </summary>
    public int? RegistrarMovimiento(int productoId, string tipo, int cantidad)
    {
        string sqlActualizar;
        if (tipo == Movimiento.Entrada)
        {
            sqlActualizar =
                "UPDATE Productos SET Existencias = Existencias + @cantidad " +
                "OUTPUT INSERTED.Existencias WHERE Id = @id;";
        }
        else if (tipo == Movimiento.Salida)
        {
            // La condición "Existencias >= @cantidad" evita existencias negativas aunque
            // otra persona esté modificando el mismo producto al mismo tiempo.
            sqlActualizar =
                "UPDATE Productos SET Existencias = Existencias - @cantidad " +
                "OUTPUT INSERTED.Existencias WHERE Id = @id AND Existencias >= @cantidad;";
        }
        else
        {
            throw new ArgumentException($"Tipo de movimiento no válido: '{tipo}'.");
        }

        using SqlConnection conexion = AbrirConexion();
        using SqlTransaction transaccion = conexion.BeginTransaction();
        try
        {
            int existenciasNuevas;
            using (SqlCommand comando = new SqlCommand(sqlActualizar, conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@cantidad", cantidad);
                comando.Parameters.AddWithValue("@id", productoId);
                object? resultado = comando.ExecuteScalar();

                if (resultado == null)
                {
                    transaccion.Rollback();
                    return null;
                }
                existenciasNuevas = Convert.ToInt32(resultado);
            }

            using (SqlCommand comando = new SqlCommand(
                "INSERT INTO Movimientos (ProductoId, Tipo, Cantidad) VALUES (@productoId, @tipo, @cantidad);",
                conexion, transaccion))
            {
                comando.Parameters.AddWithValue("@productoId", productoId);
                comando.Parameters.AddWithValue("@tipo", tipo);
                comando.Parameters.AddWithValue("@cantidad", cantidad);
                comando.ExecuteNonQuery();
            }

            transaccion.Commit();
            return existenciasNuevas;
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    // --------------------------------------------------------------- Errores

    /// <summary>Mensaje comprensible para cualquier excepción que llegue desde la capa de datos.</summary>
    public static string DescribirError(Exception ex)
    {
        return ex is SqlException errorSql
            ? TraducirError(errorSql)
            : $"Ocurrió un error inesperado: {ex.Message}";
    }

    /// <summary>Convierte los errores más comunes de SQL Server en mensajes comprensibles.</summary>
    public static string TraducirError(SqlException ex)
    {
        string texto = ex.Message.ToLowerInvariant();
        if (texto.Contains("certificate") || texto.Contains("certificado"))
        {
            return "El servidor usa un certificado que no es de confianza. " +
                   "Agregue 'TrustServerCertificate=True;' a la cadena de conexión en appsettings.json.";
        }

        switch (ex.Number)
        {
            case 4060:
                return "La base de datos no existe o no hay acceso a ella. Ejecute primero el script BaseDatos.sql.";
            case 18456:
                return "Falló el inicio de sesión. Revise la autenticación (Windows o usuario y contraseña) en la cadena de conexión.";
            case -1:
            case -2:
            case 2:
            case 53:
            case 258:
                return "No se pudo conectar al servidor. Verifique que SQL Server esté en ejecución " +
                       "y que el nombre del servidor sea correcto (por ejemplo localhost o localhost\\NOMBRE).";
            case 547:
                return "La operación no se puede completar porque existen registros relacionados.";
            case 2601:
            case 2627:
                return "Ya existe un registro con ese valor único (por ejemplo, un código repetido).";
            default:
                return $"Error de SQL Server ({ex.Number}): {ex.Message}";
        }
    }
}
