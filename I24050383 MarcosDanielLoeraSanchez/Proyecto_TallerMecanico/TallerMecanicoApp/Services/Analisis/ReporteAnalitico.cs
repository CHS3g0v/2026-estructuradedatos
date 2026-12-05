using TallerMecanicoApp.Models;

namespace TallerMecanicoApp.Services.Analisis;

internal sealed record DatosReporte(List<OrdenServicio> Ordenes, IReadOnlyList<Vehiculo> Vehiculos,
    IReadOnlyList<ServicioRealizado> Historial, IReadOnlyList<ReglaMantenimiento> Reglas);

internal sealed record IncidenciaReporte(string Sistema, string TipoFalla, int Incidencias, decimal CostoTotal);

internal sealed record AlertaReporte(int VehiculoId, string Placa, ReglaMantenimiento Regla, int KilometrajeActual,
    long KilometrajeObjetivo, bool TieneHistorial)
{
    public long KilometrosRestantes => KilometrajeObjetivo - KilometrajeActual;
    public string Estado => KilometrosRestantes switch
    {
        < 0 => "Vencido",
        0 => "Vence ahora",
        _ => "Próximo"
    };
}

internal sealed record TurnoAtencion(int Posicion, int OrdenId, string Placa, DateTime FechaEntrada,
    int Kilometraje, string FallaReportada);

internal sealed record ReporteAnalitico(DateOnly Desde, DateOnly Hasta, int OrdenesEntregadas, decimal TotalFacturado,
    decimal? PromedioPorOrden, IReadOnlyList<IncidenciaReporte> Ranking, IReadOnlyList<AlertaReporte> Alertas,
    IReadOnlyList<TurnoAtencion> Cola);
