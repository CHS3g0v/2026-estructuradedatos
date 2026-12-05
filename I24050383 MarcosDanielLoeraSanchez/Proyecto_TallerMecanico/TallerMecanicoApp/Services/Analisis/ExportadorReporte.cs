using System.Text;

namespace TallerMecanicoApp.Services.Analisis;

internal static class ExportadorReporte
{
    public static void Guardar(string ruta, ReporteAnalitico reporte, string origen)
    {
        var texto = new StringBuilder();
        texto.AppendLine("AutoFix Pro | Reporte del taller");
        texto.AppendLine($"Origen: {origen}");
        texto.AppendLine($"Periodo de entrega: {reporte.Desde:dd/MM/yyyy} al {reporte.Hasta:dd/MM/yyyy}");
        texto.AppendLine();
        texto.AppendLine("MÉTRICAS DEL PERIODO");
        texto.AppendLine($"Órdenes entregadas: {reporte.OrdenesEntregadas:N0}");
        texto.AppendLine($"Total facturado: {reporte.TotalFacturado:C2}");
        texto.AppendLine($"Promedio por orden: {reporte.PromedioPorOrden?.ToString("C2") ?? "Sin órdenes entregadas"}");
        texto.AppendLine();
        texto.AppendLine("RANKING DE FALLAS CONFIRMADAS DEL PERIODO");
        if (reporte.Ranking.Count == 0)
        {
            texto.AppendLine("Sin fallas confirmadas en el periodo.");
        }

        for (int i = 0; i < reporte.Ranking.Count; i++)
        {
            IncidenciaReporte falla = reporte.Ranking[i];
            texto.AppendLine($"{i + 1}. {falla.Sistema} / {falla.TipoFalla} | Incidencias: {falla.Incidencias:N0} | Costo atribuido: {falla.CostoTotal:C2}");
        }

        texto.AppendLine();
        texto.AppendLine("ALERTAS PREVENTIVAS ACTUALES");
        if (reporte.Alertas.Count == 0)
        {
            texto.AppendLine("Sin servicios próximos o vencidos.");
        }

        foreach (AlertaReporte alerta in reporte.Alertas)
        {
            string baseCalculo = alerta.TieneHistorial ? "último servicio registrado" : "sin historial, desde 0 km";
            texto.AppendLine($"- {alerta.Placa} | {alerta.Estado} | {EnUnaLinea(alerta.Regla.ServicioSugerido)}");
            texto.AppendLine($"  Actual: {alerta.KilometrajeActual:N0} km | Objetivo: {alerta.KilometrajeObjetivo:N0} km | Restantes: {alerta.KilometrosRestantes:N0} km | Base: {baseCalculo}");
            texto.AppendLine($"  Refacciones: {EnUnaLinea(alerta.Regla.RefaccionesRequeridas)}");
        }

        texto.AppendLine();
        texto.AppendLine($"COLA ACTUAL DE ATENCIÓN (FIFO) | En espera: {reporte.Cola.Count:N0}");
        if (reporte.Cola.Count == 0)
        {
            texto.AppendLine("Sin órdenes en espera.");
        }

        foreach (TurnoAtencion turno in reporte.Cola)
        {
            texto.AppendLine($"{turno.Posicion}. Orden #{turno.OrdenId} | {turno.Placa} | {turno.FechaEntrada:g} | {turno.Kilometraje:N0} km | {EnUnaLinea(turno.FallaReportada)}");
        }

        File.WriteAllText(ruta, texto.ToString(), Encoding.UTF8);
    }

    private static string EnUnaLinea(string texto) =>
        texto.ReplaceLineEndings(" ").Replace('\t', ' ').Trim();
}
