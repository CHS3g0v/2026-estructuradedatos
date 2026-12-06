namespace TallerMecanicoApp.Models;

// Sistema y TipoFalla son los nombres que devuelve el repositorio al unir sus catálogos.
public sealed class DetalleFalla
{
    public DetalleFalla(int ordenFallaId, int sistemaId, int tipoFallaId, string sistema, string tipoFalla,
        string componente, string? descripcion = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ordenFallaId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sistemaId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tipoFallaId);
        ArgumentException.ThrowIfNullOrWhiteSpace(sistema);
        ArgumentException.ThrowIfNullOrWhiteSpace(tipoFalla);
        ArgumentException.ThrowIfNullOrWhiteSpace(componente);

        OrdenFallaId = ordenFallaId;
        SistemaId = sistemaId;
        TipoFallaId = tipoFallaId;
        Sistema = sistema.Trim();
        TipoFalla = tipoFalla.Trim();
        Componente = componente.Trim();
        Descripcion = descripcion?.Trim();
    }

    public int OrdenFallaId { get; }
    public int SistemaId { get; }
    public int TipoFallaId { get; }
    public string Sistema { get; }
    public string TipoFalla { get; }
    public string Componente { get; }
    public string? Descripcion { get; }

    public (string Sistema, string TipoFalla) ClaveAgrupacion => (Sistema, TipoFalla);
}
