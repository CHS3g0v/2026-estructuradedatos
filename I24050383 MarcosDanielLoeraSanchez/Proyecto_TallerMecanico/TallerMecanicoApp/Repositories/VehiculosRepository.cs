using System.Data;
using Microsoft.Data.SqlClient;
using TallerMecanicoApp.Models;

namespace TallerMecanicoApp.Repositories;

internal sealed class VehiculosRepository
{
    public DataTable Buscar(string filtro)
    {
        const string sql = """
            SELECT v.VehiculoID AS [ID], v.Placa AS [Placa], v.Marca AS [Marca], v.Modelo AS [Modelo],
                   v.Anio AS [Año], v.Color AS [Color], v.VIN AS [Número VIN],
                   CONCAT_WS(N' ', c.Nombre, c.Apellido) AS [Dueño]
            FROM dbo.Vehiculos AS v
            INNER JOIN dbo.Clientes AS c ON c.ClienteID = v.ClienteID
            WHERE v.Placa LIKE @filtro OR v.Marca LIKE @filtro OR v.Modelo LIKE @filtro
               OR v.VIN LIKE @filtro OR c.Nombre LIKE @filtro OR c.Apellido LIKE @filtro
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        ComandosSql.AgregarFiltro(comando, filtro);
        conexion.Open();
        return ComandosSql.CargarTabla(comando);
    }

    public DataTable ObtenerParaSeleccion()
    {
        const string sql = """
            SELECT VehiculoID, CONCAT(Placa, N' - ', Marca, N' ', Modelo, N' (', Anio, N')') AS Descripcion
            FROM dbo.Vehiculos
            ORDER BY Placa, VehiculoID
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        return ComandosSql.CargarTabla(comando);
    }

    public List<Vehiculo> ObtenerParaBusqueda()
    {
        const string sql = """
            SELECT VehiculoID, ClienteID, Placa, Marca, Modelo, Anio, Color, VIN
            FROM dbo.Vehiculos;
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();
        var vehiculos = new List<Vehiculo>();
        while (lector.Read())
        {
            vehiculos.Add(new Vehiculo(lector.GetInt32(0), lector.GetInt32(1), lector.GetString(2),
                lector.GetString(3), lector.IsDBNull(4) ? null : lector.GetString(4), lector.GetInt32(5),
                lector.IsDBNull(6) ? null : lector.GetString(6), lector.IsDBNull(7) ? null : lector.GetString(7)));
        }

        return vehiculos;
    }

    public int Registrar(int clienteId, string placa, string marca, string modelo, int anio, string color, string vin)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(clienteId);
        if (!Vehiculo.EsAnioValidoParaRegistro(anio))
        {
            throw new ArgumentOutOfRangeException(nameof(anio), "El año del vehículo está fuera del rango permitido.");
        }

        const string sql = """
            INSERT INTO dbo.Vehiculos (ClienteID, Placa, Marca, Modelo, Anio, Color, VIN)
            VALUES (@clienteId, @placa, @marca, @modelo, @anio, @color, @vin);
            SELECT CONVERT(INT, SCOPE_IDENTITY());
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@clienteId", SqlDbType.Int).Value = clienteId;
        comando.Parameters.Add("@anio", SqlDbType.Int).Value = anio;
        ComandosSql.AgregarTexto(comando, "@placa", 20, placa.ToUpperInvariant());
        ComandosSql.AgregarTexto(comando, "@marca", 100, marca);
        ComandosSql.AgregarTexto(comando, "@modelo", 100, modelo, requerido: false);
        ComandosSql.AgregarTexto(comando, "@color", 60, color, requerido: false);
        ComandosSql.AgregarTexto(comando, "@vin", 32, vin.ToUpperInvariant(), requerido: false);
        conexion.Open();

        return comando.ExecuteScalar() is int vehiculoId
            ? vehiculoId
            : throw new InvalidOperationException("SQL Server no devolvió el ID del vehículo registrado.");
    }
}
