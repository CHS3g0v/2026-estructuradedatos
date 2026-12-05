using System.Data;
using Microsoft.Data.SqlClient;

namespace TallerMecanicoApp.Repositories;

internal static class ComandosSql
{
    public const decimal ImporteMaximo = 9_999_999_999.99m;

    public static bool EsImporteValido(decimal importe) =>
        importe >= 0 && importe <= ImporteMaximo && decimal.Round(importe, 2) == importe;

    public static void AgregarImporte(SqlCommand comando, string nombre, decimal importe)
    {
        if (!EsImporteValido(importe))
        {
            throw new ArgumentOutOfRangeException(nameof(importe),
                "El importe debe ser no negativo y tener hasta diez enteros y dos decimales.");
        }

        var parametro = comando.Parameters.Add(nombre, SqlDbType.Decimal);
        parametro.Precision = 12;
        parametro.Scale = 2;
        parametro.Value = importe;
    }

    public static DataTable CargarTabla(SqlCommand comando)
    {
        using var adaptador = new SqlDataAdapter(comando);
        var tabla = new DataTable();
        try
        {
            adaptador.Fill(tabla);
            return tabla;
        }
        catch
        {
            tabla.Dispose();
            throw;
        }
    }

    public static void AgregarFiltro(SqlCommand comando, string filtro)
    {
        filtro = filtro.Trim();
        if (filtro.Length > 3998)
        {
            throw new ArgumentException("El filtro admite hasta 3998 caracteres.", nameof(filtro));
        }

        comando.Parameters.Add("@filtro", SqlDbType.NVarChar, 4000).Value = $"%{filtro}%";
    }

    public static void AgregarTexto(SqlCommand comando, string parametro, int longitud, string? valor,
        bool requerido = true)
    {
        string? texto = string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
        if (requerido && texto is null)
        {
            throw new ArgumentException($"El campo {parametro.TrimStart('@')} es obligatorio.");
        }

        if (texto?.Length > longitud)
        {
            throw new ArgumentException($"El campo {parametro.TrimStart('@')} admite hasta {longitud} caracteres.");
        }

        comando.Parameters.Add(parametro, SqlDbType.NVarChar, longitud).Value = (object?)texto ?? DBNull.Value;
    }
}
