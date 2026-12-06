using System.Data;
using Microsoft.Data.SqlClient;
using TallerMecanicoApp.Models;

namespace TallerMecanicoApp.Repositories;

internal sealed class MantenimientoRepository
{
    public DataTable BuscarReglas(string filtro)
    {
        const string sql = """
            SELECT MantenimientoID AS [ID], Marca AS [Marca], Modelo AS [Modelo],
                   KilometrajeIntervalo AS [Intervalo (KM)], ServicioSugerido AS [Servicio Sugerido],
                   RefaccionesRequeridas AS [Refacciones Requeridas]
            FROM dbo.CatalogoMantenimiento
            WHERE Marca LIKE @filtro OR Modelo LIKE @filtro OR ServicioSugerido LIKE @filtro
            ORDER BY Marca, Modelo, KilometrajeIntervalo, MantenimientoID
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        ComandosSql.AgregarFiltro(comando, filtro);
        conexion.Open();
        return ComandosSql.CargarTabla(comando);
    }

    public void RegistrarRegla(string marca, string modelo, int intervalo, string servicio, string refacciones)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(intervalo);
        const string sql = """
            INSERT INTO dbo.CatalogoMantenimiento
                (Marca, Modelo, KilometrajeIntervalo, ServicioSugerido, RefaccionesRequeridas)
            VALUES (@marca, @modelo, @intervalo, @servicio, @refacciones)
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        ComandosSql.AgregarTexto(comando, "@marca", 100, marca);
        ComandosSql.AgregarTexto(comando, "@modelo", 100, modelo);
        ComandosSql.AgregarTexto(comando, "@servicio", 200, servicio);
        ComandosSql.AgregarTexto(comando, "@refacciones", 1000, refacciones);
        comando.Parameters.Add("@intervalo", SqlDbType.Int).Value = intervalo;
        conexion.Open();
        comando.ExecuteNonQuery();
    }

    public List<(ReglaMantenimiento Regla, ServicioRealizado? UltimoServicio)> ObtenerPlan(int vehiculoId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vehiculoId);
        const string sql = """
            WITH Historial AS (
                SELECT m.MantenimientoID, m.MantenimientoRealizadoID, m.OrdenID,
                       m.FechaServicio, m.KilometrajeServicio,
                       ROW_NUMBER() OVER (
                           PARTITION BY m.MantenimientoID
                           ORDER BY m.FechaServicio DESC, m.MantenimientoRealizadoID DESC
                       ) AS Posicion
                FROM dbo.MantenimientosRealizados AS m
                INNER JOIN dbo.OrdenesServicio AS o ON o.OrdenID = m.OrdenID
                WHERE o.VehiculoID = @vehiculoId
            )
            SELECT c.MantenimientoID, c.Marca, c.Modelo, c.KilometrajeIntervalo,
                   c.ServicioSugerido, c.RefaccionesRequeridas,
                   h.MantenimientoRealizadoID, h.OrdenID, h.FechaServicio, h.KilometrajeServicio
            FROM dbo.Vehiculos AS v
            INNER JOIN dbo.CatalogoMantenimiento AS c ON c.Marca = v.Marca AND c.Modelo = v.Modelo
            LEFT JOIN Historial AS h ON h.MantenimientoID = c.MantenimientoID AND h.Posicion = 1
            WHERE v.VehiculoID = @vehiculoId
            ORDER BY c.KilometrajeIntervalo, c.MantenimientoID
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@vehiculoId", SqlDbType.Int).Value = vehiculoId;
        conexion.Open();

        var plan = new List<(ReglaMantenimiento, ServicioRealizado?)>();
        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            var regla = new ReglaMantenimiento(lector.GetInt32(0), lector.GetString(1), lector.GetString(2),
                lector.GetInt32(3), lector.GetString(4), lector.GetString(5));
            ServicioRealizado? ultimoServicio = lector.IsDBNull(6)
                ? null
                : new ServicioRealizado(lector.GetInt32(6), lector.GetInt32(7), vehiculoId,
                    regla.MantenimientoId, lector.GetDateTime(8), lector.GetInt32(9));
            plan.Add((regla, ultimoServicio));
        }

        return plan;
    }
}
