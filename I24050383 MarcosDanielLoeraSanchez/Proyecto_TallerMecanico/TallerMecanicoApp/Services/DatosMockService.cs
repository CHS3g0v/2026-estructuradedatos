using TallerMecanicoApp.Models;

namespace TallerMecanicoApp.Services;

// Datos ficticios. Cada llamada devuelve su propia colección y sus propios objetos.
public sealed class DatosMockService
{
    private readonly DateTime fechaReferencia;

    public DatosMockService(DateTime? fechaReferencia = null)
    {
        this.fechaReferencia = (fechaReferencia ?? DateTime.Today).Date;
    }

    public List<Vehiculo> ObtenerVehiculos() =>
    [
        new(1, 1, "DEMO-001", "Toyota", "Corolla", 2020),
        new(2, 2, "DEMO-002", "Nissan", "Versa", 2021),
        new(3, 1, "DEMO-003", "Toyota", "Corolla", 2019)
    ];

    public List<OrdenServicio> ObtenerOrdenes() =>
    [
        new(1, 1, 30_000, "Temperatura elevada y luces intermitentes.", fechaReferencia.AddDays(-30),
            EstadoOrden.Entregado, "Fuga y terminal floja.", fechaReferencia.AddDays(-29),
            fallas:
            [
                new(1, 1, 1, "Enfriamiento", "Fuga", "Manguera del radiador"),
                new(2, 2, 2, "Eléctrico", "Conexión defectuosa", "Terminal de batería")
            ],
            manoObra: [new("Cambiar manguera", 450m, 1), new("Ajustar terminal", 150m, 2)],
            refacciones: [new(1, 1, 350m, 1), new(2, 2, 50m, 2)]),
        new(2, 2, 42_500, "Pérdida de refrigerante.", fechaReferencia.AddDays(-12),
            EstadoOrden.Entregado, "Fuga en manguera.", fechaReferencia.AddDays(-11),
            fallas: [new(3, 1, 1, "Enfriamiento", "Fuga", "Manguera del radiador")],
            manoObra: [new("Cambiar manguera", 300m, 3), new("Inspección general", 100m)],
            refacciones: [new(1, 1, 350m, 3)]),
        new(3, 1, 39_800, "Revisión preventiva.", fechaReferencia.AddHours(9)),
        new(4, 3, 24_000, "Ruidos al frenar.", fechaReferencia.AddHours(10), EstadoOrden.EnDiagnostico)
    ];

    public List<ServicioRealizado> ObtenerServiciosRealizados() =>
    [
        new(1, 1, 1, 1, fechaReferencia.AddDays(-29), 30_000),
        new(2, 2, 2, 3, fechaReferencia.AddDays(-11), 42_500)
    ];

    public List<ReglaMantenimiento> ObtenerReglasMantenimiento() =>
    [
        new(1, "Toyota", "Corolla", 10_000, "Revisar sistema de enfriamiento", "Manguera y refrigerante"),
        new(2, "Toyota", "Corolla", 20_000, "Inspeccionar frenos", "Según inspección"),
        new(3, "Nissan", "Versa", 10_000, "Revisar sistema de enfriamiento", "Manguera y refrigerante")
    ];
}
