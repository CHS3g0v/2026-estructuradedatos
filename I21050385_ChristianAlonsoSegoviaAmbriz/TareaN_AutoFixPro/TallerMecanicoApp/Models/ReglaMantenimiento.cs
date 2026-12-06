namespace TallerMecanicoApp.Models;

public sealed class ReglaMantenimiento
{
    public ReglaMantenimiento(int mantenimientoId, string marca, string modelo, int kilometrajeIntervalo,
        string servicioSugerido, string refaccionesRequeridas)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mantenimientoId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kilometrajeIntervalo);
        ArgumentException.ThrowIfNullOrWhiteSpace(marca);
        ArgumentException.ThrowIfNullOrWhiteSpace(modelo);
        ArgumentException.ThrowIfNullOrWhiteSpace(servicioSugerido);
        ArgumentException.ThrowIfNullOrWhiteSpace(refaccionesRequeridas);

        MantenimientoId = mantenimientoId;
        Marca = marca.Trim();
        Modelo = modelo.Trim();
        KilometrajeIntervalo = kilometrajeIntervalo;
        ServicioSugerido = servicioSugerido.Trim();
        RefaccionesRequeridas = refaccionesRequeridas.Trim();
    }

    public int MantenimientoId { get; }
    public string Marca { get; }
    public string Modelo { get; }
    public int KilometrajeIntervalo { get; }
    public string ServicioSugerido { get; }
    public string RefaccionesRequeridas { get; }

    public bool AplicaA(Vehiculo vehiculo)
    {
        ArgumentNullException.ThrowIfNull(vehiculo);
        return string.Equals(Marca, vehiculo.Marca, StringComparison.OrdinalIgnoreCase)
            && string.Equals(Modelo, vehiculo.Modelo, StringComparison.OrdinalIgnoreCase);
    }

    public long CalcularKilometrajeObjetivo(int kilometrajeUltimoServicio)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(kilometrajeUltimoServicio);
        return (long)kilometrajeUltimoServicio + KilometrajeIntervalo;
    }
}
