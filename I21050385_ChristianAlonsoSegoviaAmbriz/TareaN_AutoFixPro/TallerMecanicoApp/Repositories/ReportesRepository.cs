using System.Data;
using Microsoft.Data.SqlClient;
using TallerMecanicoApp.Models;
using TallerMecanicoApp.Services.Analisis;

namespace TallerMecanicoApp.Repositories;

internal sealed class ReportesRepository
{
    public DatosReporte Cargar()
    {
        const string sql = """
            SELECT OrdenID, VehiculoID, KilometrajeEntrada, FallaReportada, FechaEntrada,
                   Estado, DiagnosticoTecnico, FechaEntrega
            FROM dbo.OrdenesServicio;

            SELECT f.OrdenID, f.OrdenFallaID, f.SistemaID, f.TipoFallaID, s.Nombre, t.Nombre,
                   f.Componente, f.Descripcion
            FROM dbo.OrdenFallas AS f
            INNER JOIN dbo.SistemasAutomotrices AS s ON s.SistemaID = f.SistemaID
            INNER JOIN dbo.TiposFalla AS t ON t.TipoFallaID = f.TipoFallaID;

            SELECT OrdenID, Descripcion, Costo, OrdenFallaID FROM dbo.OrdenManoObra;

            SELECT OrdenID, RefaccionID, Cantidad, PrecioUnitario, OrdenFallaID FROM dbo.OrdenRefacciones;

            SELECT VehiculoID, ClienteID, Placa, Marca, Modelo, Anio, Color, VIN FROM dbo.Vehiculos;

            SELECT m.MantenimientoRealizadoID, m.OrdenID, o.VehiculoID, m.MantenimientoID,
                   m.FechaServicio, m.KilometrajeServicio
            FROM dbo.MantenimientosRealizados AS m
            INNER JOIN dbo.OrdenesServicio AS o ON o.OrdenID = m.OrdenID;

            SELECT MantenimientoID, Marca, Modelo, KilometrajeIntervalo, ServicioSugerido, RefaccionesRequeridas
            FROM dbo.CatalogoMantenimiento;
            """;

        using var conexion = DbConfig.CrearConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable);
        using var comando = new SqlCommand(sql, conexion, transaccion);

        DatosReporte datos;
        using (var lector = comando.ExecuteReader())
        {
            var cabeceras = Leer(lector, fila => new Cabecera(fila.GetInt32(0), fila.GetInt32(1), fila.GetInt32(2),
                fila.GetString(3), fila.GetDateTime(4), EstadoOrdenSql.DesdeValorSql(fila.GetString(5)),
                TextoOpcional(fila, 6), fila.IsDBNull(7) ? null : fila.GetDateTime(7)));

            // Los tres conjuntos de detalle se materializan por separado. No se cruzan importes en SQL.
            lector.NextResult();
            var fallas = LeerDetalle(lector, fila => new DetalleFalla(fila.GetInt32(1), fila.GetInt32(2),
                fila.GetInt32(3), fila.GetString(4), fila.GetString(5), fila.GetString(6), TextoOpcional(fila, 7)));

            lector.NextResult();
            var manoObra = LeerDetalle(lector, fila => new LineaManoObra(fila.GetString(1),
                fila.GetDecimal(2), IdOpcional(fila, 3)));

            lector.NextResult();
            var refacciones = LeerDetalle(lector, fila => new LineaRefaccion(fila.GetInt32(1),
                fila.GetInt32(2), fila.GetDecimal(3), IdOpcional(fila, 4)));

            lector.NextResult();
            var vehiculos = Leer(lector, fila => new Vehiculo(fila.GetInt32(0), fila.GetInt32(1), fila.GetString(2),
                fila.GetString(3), TextoOpcional(fila, 4), fila.GetInt32(5), TextoOpcional(fila, 6), TextoOpcional(fila, 7)));

            lector.NextResult();
            var historial = Leer(lector, fila => new ServicioRealizado(fila.GetInt32(0), fila.GetInt32(1),
                fila.GetInt32(2), fila.GetInt32(3), fila.GetDateTime(4), fila.GetInt32(5)));

            lector.NextResult();
            var reglas = Leer(lector, fila => new ReglaMantenimiento(fila.GetInt32(0), fila.GetString(1),
                fila.GetString(2), fila.GetInt32(3), fila.GetString(4), fila.GetString(5)));

            var ordenes = new List<OrdenServicio>(cabeceras.Count);
            foreach (Cabecera cabecera in cabeceras)
            {
                ordenes.Add(new OrdenServicio(cabecera.Id, cabecera.VehiculoId, cabecera.Kilometraje,
                    cabecera.Falla, cabecera.FechaEntrada, cabecera.Estado, cabecera.Diagnostico,
                    cabecera.FechaEntrega, fallas.GetValueOrDefault(cabecera.Id),
                    manoObra.GetValueOrDefault(cabecera.Id), refacciones.GetValueOrDefault(cabecera.Id)));
            }

            datos = new DatosReporte(ordenes, vehiculos, historial, reglas);
        }

        transaccion.Commit();
        return datos;
    }

    private static List<T> Leer<T>(SqlDataReader lector, Func<SqlDataReader, T> convertir)
    {
        var filas = new List<T>();
        while (lector.Read())
        {
            filas.Add(convertir(lector));
        }

        return filas;
    }

    private static Dictionary<int, List<T>> LeerDetalle<T>(SqlDataReader lector, Func<SqlDataReader, T> convertir)
    {
        var indice = new Dictionary<int, List<T>>();
        while (lector.Read())
        {
            int ordenId = lector.GetInt32(0);
            if (!indice.TryGetValue(ordenId, out var filas))
            {
                filas = new List<T>();
                indice.Add(ordenId, filas);
            }

            filas.Add(convertir(lector));
        }

        return indice;
    }

    private static string? TextoOpcional(SqlDataReader lector, int indice) =>
        lector.IsDBNull(indice) ? null : lector.GetString(indice);

    private static int? IdOpcional(SqlDataReader lector, int indice) =>
        lector.IsDBNull(indice) ? null : lector.GetInt32(indice);

    private sealed record Cabecera(int Id, int VehiculoId, int Kilometraje, string Falla,
        DateTime FechaEntrada, EstadoOrden Estado, string? Diagnostico, DateTime? FechaEntrega);
}
