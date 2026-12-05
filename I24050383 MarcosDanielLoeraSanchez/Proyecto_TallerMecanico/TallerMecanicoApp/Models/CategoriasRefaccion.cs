namespace TallerMecanicoApp.Models;

internal static class CategoriasRefaccion
{
    public const string Predeterminada = "Motor y Afinación";

    public static IReadOnlyList<string> Todas { get; } = Array.AsReadOnly(new[]
    {
        Predeterminada, "Sistema de Enfriamiento", "Sistema Eléctrico",
        "Suspensión y Dirección", "Frenos", "Transmisión"
    });

    public static string Validar(string categoria)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(categoria);
        string? conocida = Todas.FirstOrDefault(valor => string.Equals(valor, categoria.Trim(), StringComparison.OrdinalIgnoreCase));
        return conocida ?? throw new ArgumentException("Selecciona una categoría del catálogo.", nameof(categoria));
    }
}
