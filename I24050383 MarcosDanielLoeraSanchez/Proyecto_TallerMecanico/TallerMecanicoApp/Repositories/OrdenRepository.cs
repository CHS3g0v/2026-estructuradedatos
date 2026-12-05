using System.Data;
using Microsoft.Data.SqlClient;
using TallerMecanicoApp.Models;

namespace TallerMecanicoApp.Repositories;

internal sealed record DatosDashboard(
    int AutosEnTaller, int EntradasHoy, int ListosParaEntrega, DataTable OrdenesActivas);

internal sealed class OrdenRepository
{
    public DatosDashboard ObtenerDashboard()
    {
        const string sqlIndicadores = """
            SELECT
                (SELECT COUNT(DISTINCT VehiculoID)
                 FROM dbo.OrdenesServicio WHERE Estado <> @entregado),
                (SELECT COUNT(*)
                 FROM dbo.OrdenesServicio WHERE CAST(FechaEntrada AS DATE) = CAST(GETDATE() AS DATE)),
                (SELECT COUNT(*)
                 FROM dbo.OrdenesServicio WHERE Estado = @listo)
            """;

        const string sqlOrdenes = """
            SELECT o.OrdenID AS [ID Orden],
                   v.Placa AS [Placa],
                   CONCAT(v.Marca, N' ', v.Modelo, N' (', v.Anio, N')') AS [Vehículo],
                   CONCAT_WS(N' ', c.Nombre, c.Apellido) AS [Dueño],
                   o.KilometrajeEntrada AS [Kilometraje],
                   o.FallaReportada AS [Falla Reportada],
                   o.Estado AS [Estado Actual]
            FROM dbo.OrdenesServicio AS o
            INNER JOIN dbo.Vehiculos AS v ON v.VehiculoID = o.VehiculoID
            INNER JOIN dbo.Clientes AS c ON c.ClienteID = v.ClienteID
            WHERE o.Estado <> @entregado
            ORDER BY o.FechaEntrada DESC, o.OrdenID DESC
            """;

        using var conexion = DbConfig.CrearConexion();
        using var indicadores = new SqlCommand(sqlIndicadores, conexion);
        indicadores.Parameters.Add("@entregado", SqlDbType.NVarChar, 24).Value = EstadoOrden.Entregado.AValorSql();
        indicadores.Parameters.Add("@listo", SqlDbType.NVarChar, 24).Value = EstadoOrden.ListoParaEntrega.AValorSql();
        conexion.Open();

        int autosEnTaller;
        int entradasHoy;
        int listosParaEntrega;
        using (var lector = indicadores.ExecuteReader())
        {
            if (!lector.Read())
            {
                throw new InvalidOperationException("SQL Server no devolvió los indicadores del dashboard.");
            }

            autosEnTaller = lector.GetInt32(0);
            entradasHoy = lector.GetInt32(1);
            listosParaEntrega = lector.GetInt32(2);
        }

        using var ordenes = new SqlCommand(sqlOrdenes, conexion);
        ordenes.Parameters.Add("@entregado", SqlDbType.NVarChar, 24).Value = EstadoOrden.Entregado.AValorSql();
        return new DatosDashboard(autosEnTaller, entradasHoy, listosParaEntrega, ComandosSql.CargarTabla(ordenes));
    }

    public void RegistrarEntrada(int vehiculoId, int kilometrajeEntrada, string fallaReportada, EstadoOrden estado)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vehiculoId);
        ArgumentOutOfRangeException.ThrowIfNegative(kilometrajeEntrada);
        if (estado != EstadoOrden.Recibido)
        {
            throw new ArgumentException("Una orden nueva debe comenzar en Recibido.", nameof(estado));
        }

        const string sql = """
            INSERT INTO dbo.OrdenesServicio
                (VehiculoID, KilometrajeEntrada, FallaReportada, DiagnosticoTecnico, Estado)
            VALUES (@vehiculoId, @kilometraje, @falla, @diagnostico, @estado);
            """;

        using var conexion = DbConfig.CrearConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable);
        ValidarKilometrajeEntrada(conexion, transaccion, vehiculoId, kilometrajeEntrada);

        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add("@vehiculoId", SqlDbType.Int).Value = vehiculoId;
        comando.Parameters.Add("@kilometraje", SqlDbType.Int).Value = kilometrajeEntrada;
        comando.Parameters.Add("@estado", SqlDbType.NVarChar, 24).Value = estado.AValorSql();
        comando.Parameters.Add("@diagnostico", SqlDbType.NVarChar, 2000).Value = OrdenServicio.DiagnosticoPendiente;
        ComandosSql.AgregarTexto(comando, "@falla", 1000, fallaReportada);
        comando.ExecuteNonQuery();
        transaccion.Commit();
    }

    private static void ValidarKilometrajeEntrada(SqlConnection conexion, SqlTransaction transaccion,
        int vehiculoId, int kilometrajeEntrada)
    {
        // El bloqueo del vehículo serializa dos altas para la misma unidad, incluso sin historial.
        const string sql = """
            SELECT VehiculoID FROM dbo.Vehiculos WITH (UPDLOCK, HOLDLOCK)
            WHERE VehiculoID = @vehiculoId;

            SELECT TOP (1) lectura.Kilometraje
            FROM (
                SELECT KilometrajeEntrada AS Kilometraje, FechaEntrada AS Fecha
                FROM dbo.OrdenesServicio WHERE VehiculoID = @vehiculoId
                UNION ALL
                SELECT m.KilometrajeServicio, m.FechaServicio
                FROM dbo.MantenimientosRealizados AS m
                INNER JOIN dbo.OrdenesServicio AS o ON o.OrdenID = m.OrdenID
                WHERE o.VehiculoID = @vehiculoId
            ) AS lectura
            ORDER BY lectura.Fecha DESC, lectura.Kilometraje DESC;
            """;

        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add("@vehiculoId", SqlDbType.Int).Value = vehiculoId;
        using var lector = comando.ExecuteReader();
        if (!lector.Read())
        {
            throw new InvalidOperationException("El vehículo seleccionado ya no está registrado.");
        }

        lector.NextResult();
        if (!lector.Read())
        {
            return;
        }

        int ultimoKilometraje = lector.GetInt32(0);
        if (kilometrajeEntrada < ultimoKilometraje)
        {
            throw new InvalidOperationException(
                $"El kilometraje no puede ser menor que la última lectura registrada ({ultimoKilometraje:N0} km).");
        }
    }

    public int? ObtenerUltimaOrdenDeVehiculo(int vehiculoId)
    {
        const string sql = """
            SELECT TOP (1) OrdenID FROM dbo.OrdenesServicio
            WHERE VehiculoID = @vehiculoId
            ORDER BY FechaEntrada DESC, OrdenID DESC;
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@vehiculoId", SqlDbType.Int).Value = vehiculoId;
        conexion.Open();
        return comando.ExecuteScalar() is int ordenId ? ordenId : null;
    }

    public DataTable Buscar(string filtro)
    {
        const string sql = """
            SELECT o.OrdenID AS [Nº Orden], v.Placa AS [Placa Vehículo],
                   CONCAT_WS(N' ', c.Nombre, c.Apellido) AS [Cliente],
                   o.KilometrajeEntrada AS [KM Entrada], o.FallaReportada AS [Falla Reportada],
                   o.Estado AS [Estado], o.FechaEntrada AS [Fecha de Entrada]
            FROM dbo.OrdenesServicio AS o
            INNER JOIN dbo.Vehiculos AS v ON v.VehiculoID = o.VehiculoID
            INNER JOIN dbo.Clientes AS c ON c.ClienteID = v.ClienteID
            WHERE v.Placa LIKE @filtro OR c.Nombre LIKE @filtro OR c.Apellido LIKE @filtro
               OR o.Estado LIKE @filtro
            ORDER BY o.FechaEntrada DESC, o.OrdenID DESC
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        ComandosSql.AgregarFiltro(comando, filtro);
        conexion.Open();
        return ComandosSql.CargarTabla(comando);
    }

    public DetalleOrden ObtenerDetalle(int ordenId)
    {
        const string sql = """
            SELECT o.OrdenID, o.VehiculoID, o.KilometrajeEntrada, o.FallaReportada,
                   o.FechaEntrada, o.Estado, o.DiagnosticoTecnico, o.FechaEntrega,
                   CONCAT(v.Placa, N' - ', v.Marca, N' ', v.Modelo, N' (', v.Anio, N')'),
                   CONCAT_WS(N' ', c.Nombre, c.Apellido)
            FROM dbo.OrdenesServicio AS o
            INNER JOIN dbo.Vehiculos AS v ON v.VehiculoID = o.VehiculoID
            INNER JOIN dbo.Clientes AS c ON c.ClienteID = v.ClienteID
            WHERE o.OrdenID = @ordenId;

            SELECT f.OrdenFallaID, f.SistemaID, f.TipoFallaID, s.Nombre, t.Nombre, f.Componente, f.Descripcion
            FROM dbo.OrdenFallas AS f
            INNER JOIN dbo.SistemasAutomotrices AS s ON s.SistemaID = f.SistemaID
            INNER JOIN dbo.TiposFalla AS t ON t.TipoFallaID = f.TipoFallaID
            WHERE f.OrdenID = @ordenId
            ORDER BY f.OrdenFallaID;

            SELECT Descripcion, Costo, OrdenFallaID
            FROM dbo.OrdenManoObra
            WHERE OrdenID = @ordenId
            ORDER BY OrdenManoObraID;

            SELECT r.RefaccionID, r.Cantidad, r.PrecioUnitario, r.OrdenFallaID, i.Nombre
            FROM dbo.OrdenRefacciones AS r
            INNER JOIN dbo.Inventario AS i ON i.RefaccionID = r.RefaccionID
            WHERE r.OrdenID = @ordenId
            ORDER BY r.OrdenRefaccionID;

            SELECT c.ServicioSugerido, m.FechaServicio, m.KilometrajeServicio
            FROM dbo.MantenimientosRealizados AS m
            INNER JOIN dbo.CatalogoMantenimiento AS c ON c.MantenimientoID = m.MantenimientoID
            WHERE m.OrdenID = @ordenId
            ORDER BY m.FechaServicio, m.MantenimientoRealizadoID;
            """;

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ordenId);
        using var conexion = DbConfig.CrearConexion();
        conexion.Open();
        // La cabecera queda protegida mientras se materializan sus colecciones.
        using var transaccion = conexion.BeginTransaction(IsolationLevel.RepeatableRead);
        using var comando = CrearComandoOrden(sql, ordenId, conexion, transaccion);

        DetalleOrden detalle;
        using (var lector = comando.ExecuteReader())
        {
            var cabecera = LeerCabecera(lector);
            string vehiculo = lector.GetString(8);
            string cliente = lector.GetString(9);
            var fallas = new List<DetalleFalla>();
            var manoObra = new List<LineaManoObra>();
            var refacciones = new List<LineaRefaccion>();
            var nombresRefacciones = new Dictionary<int, string>();
            var servicios = new List<MantenimientoEnOrden>();

            lector.NextResult();
            while (lector.Read())
            {
                fallas.Add(new DetalleFalla(lector.GetInt32(0), lector.GetInt32(1), lector.GetInt32(2),
                    lector.GetString(3), lector.GetString(4), lector.GetString(5), TextoOpcional(lector, 6)));
            }

            lector.NextResult();
            while (lector.Read())
            {
                manoObra.Add(new LineaManoObra(lector.GetString(0), lector.GetDecimal(1), IdOpcional(lector, 2)));
            }

            lector.NextResult();
            while (lector.Read())
            {
                int refaccionId = lector.GetInt32(0);
                refacciones.Add(new LineaRefaccion(refaccionId, lector.GetInt32(1), lector.GetDecimal(2), IdOpcional(lector, 3)));
                nombresRefacciones[refaccionId] = lector.GetString(4);
            }

            lector.NextResult();
            while (lector.Read())
            {
                servicios.Add(new MantenimientoEnOrden(lector.GetString(0), lector.GetDateTime(1), lector.GetInt32(2)));
            }

            detalle = new DetalleOrden(cabecera.CrearOrden(fallas, manoObra, refacciones),
                vehiculo, cliente, nombresRefacciones, servicios);
        }

        transaccion.Commit();
        return detalle;
    }

    public CatalogosOrden ObtenerCatalogos(int ordenId)
    {
        const string sql = """
            SELECT SistemaID, Nombre FROM dbo.SistemasAutomotrices ORDER BY Nombre;
            SELECT TipoFallaID, Nombre FROM dbo.TiposFalla ORDER BY Nombre;
            SELECT c.MantenimientoID, c.ServicioSugerido
            FROM dbo.OrdenesServicio AS o
            INNER JOIN dbo.Vehiculos AS v ON v.VehiculoID = o.VehiculoID
            INNER JOIN dbo.CatalogoMantenimiento AS c ON c.Marca = v.Marca AND c.Modelo = v.Modelo
            WHERE o.OrdenID = @ordenId
              AND NOT EXISTS (SELECT 1 FROM dbo.MantenimientosRealizados AS m
                              WHERE m.OrdenID = @ordenId AND m.MantenimientoID = c.MantenimientoID)
            ORDER BY c.KilometrajeIntervalo, c.MantenimientoID;
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = CrearComandoOrden(sql, ordenId, conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();
        var sistemas = LeerOpciones(lector);
        lector.NextResult();
        var tipos = LeerOpciones(lector);
        lector.NextResult();
        return new CatalogosOrden(sistemas, tipos, LeerOpciones(lector));
    }

    public void GuardarDiagnostico(int ordenId, string diagnostico)
    {
        const string sql = "UPDATE dbo.OrdenesServicio SET DiagnosticoTecnico = @diagnostico WHERE OrdenID = @ordenId;";
        EjecutarEdicion(ordenId, (conexion, transaccion, _, _) =>
        {
            using var comando = CrearComandoOrden(sql, ordenId, conexion, transaccion);
            ComandosSql.AgregarTexto(comando, "@diagnostico", 2000, diagnostico, requerido: false);
            comando.ExecuteNonQuery();
        });
    }

    public void AgregarFalla(int ordenId, int sistemaId, int tipoFallaId, string componente, string descripcion)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sistemaId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tipoFallaId);
        const string sql = """
            INSERT INTO dbo.OrdenFallas (OrdenID, SistemaID, TipoFallaID, Componente, Descripcion)
            VALUES (@ordenId, @sistemaId, @tipoFallaId, @componente, @descripcion);
            """;

        EjecutarEdicion(ordenId, (conexion, transaccion, _, _) =>
        {
            using var comando = CrearComandoOrden(sql, ordenId, conexion, transaccion);
            comando.Parameters.Add("@sistemaId", SqlDbType.Int).Value = sistemaId;
            comando.Parameters.Add("@tipoFallaId", SqlDbType.Int).Value = tipoFallaId;
            ComandosSql.AgregarTexto(comando, "@componente", 160, componente);
            ComandosSql.AgregarTexto(comando, "@descripcion", 1000, descripcion, requerido: false);
            comando.ExecuteNonQuery();
        });
    }

    public void AgregarManoObra(int ordenId, LineaManoObra linea)
    {
        const string sql = """
            INSERT INTO dbo.OrdenManoObra (OrdenID, OrdenFallaID, Descripcion, Costo)
            SELECT @ordenId, @fallaId, @descripcion, @costo
            WHERE @fallaId IS NULL OR EXISTS (
                SELECT 1 FROM dbo.OrdenFallas WHERE OrdenID = @ordenId AND OrdenFallaID = @fallaId);
            """;

        EjecutarEdicion(ordenId, (conexion, transaccion, _, _) =>
        {
            using var comando = CrearComandoOrden(sql, ordenId, conexion, transaccion);
            AgregarParametroFalla(comando, linea.OrdenFallaId);
            ComandosSql.AgregarTexto(comando, "@descripcion", 300, linea.Descripcion);
            ComandosSql.AgregarImporte(comando, "@costo", linea.Costo);
            InsertarLinea(comando);
        });
    }

    public void AgregarRefaccion(int ordenId, LineaRefaccion linea)
    {
        const string sql = """
            INSERT INTO dbo.OrdenRefacciones (OrdenID, OrdenFallaID, RefaccionID, Cantidad, PrecioUnitario)
            SELECT @ordenId, @fallaId, @refaccionId, @cantidad, @precio
            WHERE @fallaId IS NULL OR EXISTS (
                SELECT 1 FROM dbo.OrdenFallas WHERE OrdenID = @ordenId AND OrdenFallaID = @fallaId);
            """;

        EjecutarEdicion(ordenId, (conexion, transaccion, _, _) =>
        {
            using var comando = CrearComandoOrden(sql, ordenId, conexion, transaccion);
            AgregarParametroFalla(comando, linea.OrdenFallaId);
            comando.Parameters.Add("@refaccionId", SqlDbType.Int).Value = linea.RefaccionId;
            comando.Parameters.Add("@cantidad", SqlDbType.Int).Value = linea.Cantidad;
            ComandosSql.AgregarImporte(comando, "@precio", linea.PrecioUnitario);

            InventarioRepository.DescontarStock(conexion, transaccion, linea.RefaccionId, linea.Cantidad);
            InsertarLinea(comando);
        });
    }

    public void RegistrarMantenimiento(int ordenId, int mantenimientoId, int kilometraje)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mantenimientoId);
        ArgumentOutOfRangeException.ThrowIfNegative(kilometraje);
        const string sql = """
            INSERT INTO dbo.MantenimientosRealizados (OrdenID, MantenimientoID, KilometrajeServicio)
            SELECT o.OrdenID, c.MantenimientoID, @kilometraje
            FROM dbo.OrdenesServicio AS o
            INNER JOIN dbo.Vehiculos AS v ON v.VehiculoID = o.VehiculoID
            INNER JOIN dbo.CatalogoMantenimiento AS c ON c.Marca = v.Marca AND c.Modelo = v.Modelo
            WHERE o.OrdenID = @ordenId AND c.MantenimientoID = @mantenimientoId
              AND NOT EXISTS (SELECT 1 FROM dbo.MantenimientosRealizados
                              WHERE OrdenID = @ordenId AND MantenimientoID = @mantenimientoId);
            """;

        EjecutarEdicion(ordenId, (conexion, transaccion, cabecera, _) =>
        {
            if (kilometraje < cabecera.Kilometraje)
            {
                throw new InvalidOperationException("El kilometraje del servicio no puede ser menor al de entrada.");
            }

            using var comando = CrearComandoOrden(sql, ordenId, conexion, transaccion);
            comando.Parameters.Add("@mantenimientoId", SqlDbType.Int).Value = mantenimientoId;
            comando.Parameters.Add("@kilometraje", SqlDbType.Int).Value = kilometraje;
            if (comando.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException("La regla no aplica al vehículo o ya está registrada en esta orden.");
            }
        });
    }

    public void CambiarEstado(int ordenId, EstadoOrden nuevoEstado)
    {
        const string sql = """
            UPDATE dbo.OrdenesServicio SET Estado = @estado, FechaEntrega = @fechaEntrega
            WHERE OrdenID = @ordenId;
            """;

        EjecutarEdicion(ordenId, (conexion, transaccion, cabecera, fechaServidor) =>
        {
            OrdenServicio orden = cabecera.CrearOrden();
            orden.CambiarEstado(nuevoEstado, fechaServidor);

            using var comando = CrearComandoOrden(sql, ordenId, conexion, transaccion);
            comando.Parameters.Add("@estado", SqlDbType.NVarChar, 24).Value = orden.Estado.AValorSql();
            var fechaEntrega = comando.Parameters.Add("@fechaEntrega", SqlDbType.DateTime2);
            fechaEntrega.Scale = 0;
            fechaEntrega.Value = (object?)orden.FechaEntrega ?? DBNull.Value;
            comando.ExecuteNonQuery();
        });
    }

    private static void EjecutarEdicion(int ordenId,
        Action<SqlConnection, SqlTransaction, CabeceraOrden, DateTime> editar)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ordenId);
        const string sql = """
            SELECT OrdenID, VehiculoID, KilometrajeEntrada, FallaReportada, FechaEntrada, Estado,
                   DiagnosticoTecnico, FechaEntrega, CONVERT(DATETIME2(0), SYSDATETIME())
            FROM dbo.OrdenesServicio WITH (XLOCK, HOLDLOCK)
            WHERE OrdenID = @ordenId;
            """;

        using var conexion = DbConfig.CrearConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();
        using var comando = CrearComandoOrden(sql, ordenId, conexion, transaccion);
        CabeceraOrden cabecera;
        DateTime fechaServidor;
        using (var lector = comando.ExecuteReader())
        {
            cabecera = LeerCabecera(lector);
            fechaServidor = lector.GetDateTime(8);
        }

        if (cabecera.Estado == EstadoOrden.Entregado)
        {
            throw new InvalidOperationException("La orden ya fue entregada y solo se puede consultar.");
        }

        // Todas las ediciones bloquean primero la orden. Si falla una operación,
        // Dispose revierte la transacción sin confirmar, incluido el descuento de stock.
        editar(conexion, transaccion, cabecera, fechaServidor);
        transaccion.Commit();
    }

    private static SqlCommand CrearComandoOrden(string sql, int ordenId, SqlConnection conexion,
        SqlTransaction? transaccion = null)
    {
        var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add("@ordenId", SqlDbType.Int).Value = ordenId;
        return comando;
    }

    private static CabeceraOrden LeerCabecera(SqlDataReader lector)
    {
        if (!lector.Read())
        {
            throw new InvalidOperationException("La orden de servicio ya no está disponible.");
        }

        return new CabeceraOrden(lector.GetInt32(0), lector.GetInt32(1), lector.GetInt32(2),
            lector.GetString(3), lector.GetDateTime(4), EstadoOrdenSql.DesdeValorSql(lector.GetString(5)),
            TextoOpcional(lector, 6), lector.IsDBNull(7) ? null : lector.GetDateTime(7));
    }

    private static List<OpcionCatalogo> LeerOpciones(SqlDataReader lector)
    {
        var opciones = new List<OpcionCatalogo>();
        while (lector.Read())
        {
            opciones.Add(new OpcionCatalogo(lector.GetInt32(0), lector.GetString(1)));
        }

        return opciones;
    }

    private static void AgregarParametroFalla(SqlCommand comando, int? fallaId)
    {
        if (fallaId is int id)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        }

        comando.Parameters.Add("@fallaId", SqlDbType.Int).Value = (object?)fallaId ?? DBNull.Value;
    }

    private static void InsertarLinea(SqlCommand comando)
    {
        if (comando.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException("La falla seleccionada no pertenece a esta orden.");
        }
    }

    private static string? TextoOpcional(SqlDataReader lector, int indice) =>
        lector.IsDBNull(indice) ? null : lector.GetString(indice);

    private static int? IdOpcional(SqlDataReader lector, int indice) =>
        lector.IsDBNull(indice) ? null : lector.GetInt32(indice);

    private sealed record CabeceraOrden(int Id, int VehiculoId, int Kilometraje, string Falla,
        DateTime FechaEntrada, EstadoOrden Estado, string? Diagnostico, DateTime? FechaEntrega)
    {
        public OrdenServicio CrearOrden(IEnumerable<DetalleFalla>? fallas = null,
            IEnumerable<LineaManoObra>? manoObra = null, IEnumerable<LineaRefaccion>? refacciones = null) =>
            new(Id, VehiculoId, Kilometraje, Falla, FechaEntrada, Estado, Diagnostico,
                FechaEntrega, fallas, manoObra, refacciones);
    }
}

internal sealed record OpcionCatalogo(int Id, string Nombre);
internal sealed record CatalogosOrden(List<OpcionCatalogo> Sistemas, List<OpcionCatalogo> Tipos, List<OpcionCatalogo> Reglas);
internal sealed record MantenimientoEnOrden(string Servicio, DateTime FechaServicio, int Kilometraje);
internal sealed record DetalleOrden(OrdenServicio Orden, string Vehiculo, string Cliente,
    IReadOnlyDictionary<int, string> NombresRefacciones, IReadOnlyList<MantenimientoEnOrden> Mantenimientos);
