using TallerMecanicoApp.Models;

namespace TallerMecanicoApp.Services;

internal sealed record AvisoMantenimiento(ReglaMantenimiento Regla, long KilometrajeObjetivo,
    long KilometrosRestantes, bool TieneHistorial);

internal static class ServicioMantenimientoPreventivo
{
    internal const int MargenAvisoKm = 500;

    public static List<AvisoMantenimiento> Evaluar(
        IEnumerable<(ReglaMantenimiento Regla, ServicioRealizado? UltimoServicio)> plan, int kilometrajeActual)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(kilometrajeActual);

        var avisos = new List<AvisoMantenimiento>();
        foreach (var (regla, ultimoServicio) in plan)
        {
            long objetivo = ultimoServicio?.CalcularProximoKilometraje(regla)
                ?? regla.CalcularKilometrajeObjetivo(0);
            long restantes = objetivo - kilometrajeActual;
            if (restantes <= MargenAvisoKm)
            {
                avisos.Add(new AvisoMantenimiento(regla, objetivo, restantes, ultimoServicio is not null));
            }
        }

        return avisos.OrderBy(aviso => aviso.KilometrosRestantes)
            .ThenBy(aviso => aviso.Regla.MantenimientoId)
            .ToList();
    }
}
