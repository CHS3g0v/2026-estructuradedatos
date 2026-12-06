namespace TallerMecanicoApp.Models;

public sealed class OrdenServicio
{
    internal const string DiagnosticoPendiente = "Pendiente de diagnóstico";

    public OrdenServicio(int ordenId, int vehiculoId, int kilometrajeEntrada, string fallaReportada,
        DateTime fechaEntrada, EstadoOrden estado = EstadoOrden.Recibido, string? diagnosticoTecnico = null,
        DateTime? fechaEntrega = null, IEnumerable<DetalleFalla>? fallas = null,
        IEnumerable<LineaManoObra>? manoObra = null, IEnumerable<LineaRefaccion>? refacciones = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ordenId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vehiculoId);
        ArgumentOutOfRangeException.ThrowIfNegative(kilometrajeEntrada);
        ArgumentException.ThrowIfNullOrWhiteSpace(fallaReportada);
        if (!Enum.IsDefined(estado))
        {
            throw new ArgumentOutOfRangeException(nameof(estado));
        }

        if ((estado == EstadoOrden.Entregado) != fechaEntrega.HasValue || fechaEntrega < fechaEntrada)
        {
            throw new ArgumentException("Una orden entregada requiere una fecha igual o posterior a su entrada.", nameof(fechaEntrega));
        }

        OrdenId = ordenId;
        VehiculoId = vehiculoId;
        KilometrajeEntrada = kilometrajeEntrada;
        FallaReportada = fallaReportada.Trim();
        FechaEntrada = fechaEntrada;
        Estado = estado;
        DiagnosticoTecnico = diagnosticoTecnico?.Trim();
        FechaEntrega = fechaEntrega;

        var fallasPorId = (fallas ?? []).ToDictionary(falla => falla.OrdenFallaId);
        var trabajos = manoObra?.ToArray() ?? [];
        var piezas = refacciones?.ToArray() ?? [];
        foreach (var linea in trabajos)
        {
            ValidarFallaVinculada(linea.OrdenFallaId, fallasPorId);
        }

        foreach (var linea in piezas)
        {
            ValidarFallaVinculada(linea.OrdenFallaId, fallasPorId);
        }

        Fallas = Array.AsReadOnly(fallasPorId.Values.ToArray());
        ManoObra = Array.AsReadOnly(trabajos);
        Refacciones = Array.AsReadOnly(piezas);
    }

    public int OrdenId { get; }
    public int VehiculoId { get; }
    public int KilometrajeEntrada { get; }
    public string FallaReportada { get; }
    public string? DiagnosticoTecnico { get; }
    public DateTime FechaEntrada { get; }
    public EstadoOrden Estado { get; private set; }
    public DateTime? FechaEntrega { get; private set; }
    public IReadOnlyList<DetalleFalla> Fallas { get; }
    public IReadOnlyList<LineaManoObra> ManoObra { get; }
    public IReadOnlyList<LineaRefaccion> Refacciones { get; }
    public EstadoOrden? SiguienteEstado => Estado switch
    {
        EstadoOrden.Recibido => EstadoOrden.EnDiagnostico,
        EstadoOrden.EnDiagnostico => EstadoOrden.EnReparacion,
        EstadoOrden.EnReparacion => EstadoOrden.ListoParaEntrega,
        EstadoOrden.ListoParaEntrega => EstadoOrden.Entregado,
        _ => null
    };

    public decimal CalcularTotal() =>
        ManoObra.Sum(linea => linea.Costo) + Refacciones.Sum(linea => linea.Subtotal);

    public decimal CalcularCostoFalla(int ordenFallaId)
    {
        if (!Fallas.Any(falla => falla.OrdenFallaId == ordenFallaId))
        {
            throw new ArgumentException("La falla no pertenece a la orden.", nameof(ordenFallaId));
        }

        return ManoObra.Where(linea => linea.OrdenFallaId == ordenFallaId).Sum(linea => linea.Costo)
            + Refacciones.Where(linea => linea.OrdenFallaId == ordenFallaId).Sum(linea => linea.Subtotal);
    }

    public void CambiarEstado(EstadoOrden nuevoEstado, DateTime? fechaCambio = null)
    {
        if (SiguienteEstado != nuevoEstado)
        {
            throw new InvalidOperationException($"La orden no puede pasar de {Estado} a {nuevoEstado}.");
        }

        if (nuevoEstado == EstadoOrden.Entregado)
        {
            if (string.IsNullOrWhiteSpace(DiagnosticoTecnico) ||
                string.Equals(DiagnosticoTecnico, DiagnosticoPendiente, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Guarda un diagnóstico técnico antes de entregar la orden.");
            }

            DateTime entrega = fechaCambio ?? DateTime.Now;
            if (entrega < FechaEntrada)
            {
                throw new ArgumentOutOfRangeException(nameof(fechaCambio), "La entrega precede la entrada.");
            }

            FechaEntrega = entrega;
        }

        Estado = nuevoEstado;
    }

    private static void ValidarFallaVinculada(int? ordenFallaId, Dictionary<int, DetalleFalla> fallas)
    {
        if (ordenFallaId is int id && !fallas.ContainsKey(id))
        {
            throw new ArgumentException("La línea de costo debe referirse a una falla de la misma orden.");
        }
    }
}

public sealed record LineaManoObra
{
    public LineaManoObra(string descripcion, decimal costo, int? ordenFallaId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(descripcion);
        ArgumentOutOfRangeException.ThrowIfNegative(costo);
        Descripcion = descripcion.Trim();
        Costo = costo;
        OrdenFallaId = ordenFallaId;
    }

    public string Descripcion { get; }
    public decimal Costo { get; }
    public int? OrdenFallaId { get; }
}

public sealed record LineaRefaccion
{
    public LineaRefaccion(int refaccionId, int cantidad, decimal precioUnitario, int? ordenFallaId = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(refaccionId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);
        ArgumentOutOfRangeException.ThrowIfNegative(precioUnitario);
        RefaccionId = refaccionId;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
        OrdenFallaId = ordenFallaId;
    }

    public int RefaccionId { get; }
    public int Cantidad { get; }
    public decimal PrecioUnitario { get; }
    public int? OrdenFallaId { get; }
    public decimal Subtotal => Cantidad * PrecioUnitario;
}
