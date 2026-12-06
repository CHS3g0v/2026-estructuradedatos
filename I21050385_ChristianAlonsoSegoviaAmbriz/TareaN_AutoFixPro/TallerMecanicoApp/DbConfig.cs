using Microsoft.Data.SqlClient;

namespace TallerMecanicoApp;

public static class DbConfig
{
    public const string VariableEntorno = "AUTOFIX_DB_CONNECTION";

    private const string ConexionLocal =
        @"Server=(localdb)\MSSQLLocalDB;Database=TallerMecanicoDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static string ConnectionString
    {
        get
        {
            string? configurada = Environment.GetEnvironmentVariable(VariableEntorno);
            return string.IsNullOrWhiteSpace(configurada) ? ConexionLocal : configurada;
        }
    }

    public static SqlConnection CrearConexion() => new(ConnectionString);
}
