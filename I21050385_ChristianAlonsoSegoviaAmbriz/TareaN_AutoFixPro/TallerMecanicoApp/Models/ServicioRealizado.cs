namespace TallerMecanicoApp.Models;

public sealed class ServicioRealizado
{
    public ServicioRealizado(int mantenimientoRealizadoId, int ordenId, int vehiculoId,
        int mantenimientoId, DateTime fechaServicio, int kilometrajeServicio)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mantenimientoRealizadoId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ordenId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vehiculoId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mantenimientoId);
        ArgumentOutOfRangeException.ThrowIfNegative(kilometrajeServicio);

        MantenimientoRealizadoId = mantenimientoRealizadoId;
        OrdenId = ordenId;
        VehiculoId = vehiculoId;
        MantenimientoId = mantenimientoId;
        FechaServicio = fechaServicio;
        KilometrajeServicio = kilometrajeServicio;
    }

    public int MantenimientoRealizadoId { get; }
    public int OrdenId { get; }
    // Se obtiene de OrdenesServicio al leer el historial.
    public int VehiculoId { get; }
    public int MantenimientoId { get; }
    public DateTime FechaServicio { get; }
    public int KilometrajeServicio { get; }

    public long CalcularProximoKilometraje(ReglaMantenimiento regla)
    {
        ArgumentNullException.ThrowIfNull(regla);
        if (regla.MantenimientoId != MantenimientoId)
        {
            throw new ArgumentException("La regla debe corresponder al servicio realizado.", nameof(regla));
        }

        return regla.CalcularKilometrajeObjetivo(KilometrajeServicio);
    }
}
