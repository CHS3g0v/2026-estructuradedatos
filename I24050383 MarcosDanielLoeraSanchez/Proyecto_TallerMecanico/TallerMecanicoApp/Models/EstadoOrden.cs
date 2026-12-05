namespace TallerMecanicoApp.Models;

public enum EstadoOrden
{
    Recibido,
    EnDiagnostico,
    EnReparacion,
    ListoParaEntrega,
    Entregado
}

public static class EstadoOrdenSql
{
    public static string AValorSql(this EstadoOrden estado) => estado switch
    {
        EstadoOrden.Recibido => "Recibido",
        EstadoOrden.EnDiagnostico => "En Diagnóstico",
        EstadoOrden.EnReparacion => "En Reparación",
        EstadoOrden.ListoParaEntrega => "Listo para Entrega",
        EstadoOrden.Entregado => "Entregado",
        _ => throw new ArgumentOutOfRangeException(nameof(estado))
    };

    public static EstadoOrden DesdeValorSql(string valor) => valor switch
    {
        "Recibido" => EstadoOrden.Recibido,
        "En Diagnóstico" => EstadoOrden.EnDiagnostico,
        "En Reparación" => EstadoOrden.EnReparacion,
        "Listo para Entrega" => EstadoOrden.ListoParaEntrega,
        "Entregado" => EstadoOrden.Entregado,
        _ => throw new ArgumentException("Estado de orden desconocido.", nameof(valor))
    };
}
