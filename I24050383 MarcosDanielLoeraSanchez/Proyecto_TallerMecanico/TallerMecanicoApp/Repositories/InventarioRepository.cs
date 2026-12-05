using System.Data;
using Microsoft.Data.SqlClient;
using TallerMecanicoApp.Models;

namespace TallerMecanicoApp.Repositories;

internal sealed record RefaccionInventario(int Id, string Codigo, string Nombre, string Categoria, int Stock,
    decimal PrecioCompra, decimal PrecioVenta, string? Ubicacion)
{
    public string Etiqueta => $"{Codigo} · {Nombre} ({(Stock == 0 ? "Agotado" : $"{Stock:N0} disponibles")})";
}

internal sealed class StockInsuficienteException() :
    InvalidOperationException("Stock insuficiente o refacción no disponible. El inventario no se modificó.")
{
}

internal sealed class InventarioRepository
{
    private const string Seleccion = """
        SELECT RefaccionID, CodigoRefaccion, Nombre, Categoria, StockActual, PrecioCompra, PrecioVenta, Ubicacion
        FROM dbo.Inventario
        """;

    public DataTable Buscar(string filtro, string? categoria = null)
    {
        const string sql = """
            SELECT RefaccionID AS [ID], CodigoRefaccion AS [Código SKU],
                   Nombre AS [Descripción de la Pieza], Categoria AS [Categoría], StockActual AS [Stock Actual],
                   PrecioCompra AS [Precio Compra], PrecioVenta AS [Precio Venta],
                   Ubicacion AS [Ubicación en Almacén]
            FROM dbo.Inventario
            WHERE (@categoria IS NULL OR Categoria = @categoria)
              AND (Nombre LIKE @filtro OR CodigoRefaccion LIKE @filtro
                   OR Categoria LIKE @filtro OR Ubicacion LIKE @filtro)
            ORDER BY Nombre, RefaccionID;
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        ComandosSql.AgregarFiltro(comando, filtro);
        ComandosSql.AgregarTexto(comando, "@categoria", 80, categoria, requerido: false);
        conexion.Open();
        return ComandosSql.CargarTabla(comando);
    }

    public List<RefaccionInventario> ObtenerCatalogo()
    {
        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(Seleccion + "\nORDER BY Nombre, RefaccionID;", conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();
        var refacciones = new List<RefaccionInventario>();
        while (lector.Read())
        {
            refacciones.Add(LeerRefaccion(lector));
        }

        return refacciones;
    }

    public RefaccionInventario? ObtenerPorId(int id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(Seleccion + "\nWHERE RefaccionID = @id;", conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
        conexion.Open();
        using var lector = comando.ExecuteReader();
        return lector.Read() ? LeerRefaccion(lector) : null;
    }

    public void Registrar(string codigo, string nombre, string categoria, int stock, decimal compra, decimal venta,
        string? ubicacion)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stock);
        using var conexion = DbConfig.CrearConexion();
        conexion.Open();
        Insertar(conexion, null, codigo, nombre, categoria, stock, compra, venta, ubicacion);
    }

    public void ActualizarDatos(int id, string codigo, string nombre, string categoria, decimal compra,
        decimal venta, string? ubicacion)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        const string sql = """
            UPDATE dbo.Inventario
            SET CodigoRefaccion = @codigo, Nombre = @nombre, Categoria = @categoria,
                PrecioCompra = @compra, PrecioVenta = @venta, Ubicacion = @ubicacion
            WHERE RefaccionID = @id;
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
        AgregarDatos(comando, codigo, nombre, categoria, compra, venta, ubicacion);
        conexion.Open();
        if (comando.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException("La refacción ya no está en el catálogo.");
        }
    }

    public int RecibirPedido(PedidoRefaccion pedido)
    {
        using var conexion = DbConfig.CrearConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();
        int? id = pedido.RefaccionId;
        if (id is null)
        {
            // Dos pedidos de una pieza nueva con el mismo SKU se reciben en una sola ficha de inventario.
            const string buscarSku = """
                SELECT RefaccionID FROM dbo.Inventario WITH (UPDLOCK, HOLDLOCK)
                WHERE CodigoRefaccion = @codigo;
                """;
            using var buscar = new SqlCommand(buscarSku, conexion, transaccion);
            ComandosSql.AgregarTexto(buscar, "@codigo", 50, pedido.Codigo);
            id = buscar.ExecuteScalar() is int existente ? existente : null;
        }

        if (id is int refaccionId)
        {
            SumarStock(conexion, transaccion, refaccionId, pedido.Cantidad);
        }
        else
        {
            id = Insertar(conexion, transaccion, pedido.Codigo, pedido.DescripcionInventario, pedido.Categoria,
                pedido.Cantidad, pedido.PrecioEstimado, pedido.PrecioEstimado, null);
        }

        transaccion.Commit();
        return id.Value;
    }

    internal static void DescontarStock(SqlConnection conexion, SqlTransaction transaccion,
        int refaccionId, int cantidad)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);
        const string sql = """
            UPDATE dbo.Inventario SET StockActual = StockActual - @cantidad
            WHERE RefaccionID = @refaccionId AND StockActual >= @cantidad;
            """;

        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add("@refaccionId", SqlDbType.Int).Value = refaccionId;
        comando.Parameters.Add("@cantidad", SqlDbType.Int).Value = cantidad;
        if (comando.ExecuteNonQuery() != 1)
        {
            throw new StockInsuficienteException();
        }
    }

    private static int Insertar(SqlConnection conexion, SqlTransaction? transaccion, string codigo, string nombre,
        string categoria, int stock, decimal compra, decimal venta, string? ubicacion)
    {
        const string sql = """
            INSERT INTO dbo.Inventario (CodigoRefaccion, Nombre, Categoria, StockActual, PrecioCompra, PrecioVenta, Ubicacion)
            VALUES (@codigo, @nombre, @categoria, @stock, @compra, @venta, @ubicacion);
            SELECT CONVERT(INT, SCOPE_IDENTITY());
            """;

        using var comando = new SqlCommand(sql, conexion, transaccion);
        AgregarDatos(comando, codigo, nombre, categoria, compra, venta, ubicacion);
        comando.Parameters.Add("@stock", SqlDbType.Int).Value = stock;
        return comando.ExecuteScalar() is int id
            ? id
            : throw new InvalidOperationException("No se pudo obtener el ID de la refacción guardada.");
    }

    private static void SumarStock(SqlConnection conexion, SqlTransaction transaccion, int id, int cantidad)
    {
        const string sql = """
            UPDATE dbo.Inventario SET StockActual = StockActual + @cantidad
            WHERE RefaccionID = @id AND StockActual <= 2147483647 - @cantidad;
            """;

        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
        comando.Parameters.Add("@cantidad", SqlDbType.Int).Value = cantidad;
        if (comando.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException("La pieza ya no está disponible o la recepción excede el stock máximo.");
        }
    }

    private static void AgregarDatos(SqlCommand comando, string codigo, string nombre, string categoria,
        decimal compra, decimal venta, string? ubicacion)
    {
        ComandosSql.AgregarTexto(comando, "@codigo", 50, codigo.ToUpperInvariant());
        ComandosSql.AgregarTexto(comando, "@nombre", 160, nombre);
        ComandosSql.AgregarTexto(comando, "@categoria", 80, CategoriasRefaccion.Validar(categoria));
        ComandosSql.AgregarTexto(comando, "@ubicacion", 120, ubicacion, requerido: false);
        ComandosSql.AgregarImporte(comando, "@compra", compra);
        ComandosSql.AgregarImporte(comando, "@venta", venta);
    }

    private static RefaccionInventario LeerRefaccion(SqlDataReader lector) =>
        new(lector.GetInt32(0), lector.GetString(1), lector.GetString(2), lector.GetString(3),
            lector.GetInt32(4), lector.GetDecimal(5), lector.GetDecimal(6),
            lector.IsDBNull(7) ? null : lector.GetString(7));
}
