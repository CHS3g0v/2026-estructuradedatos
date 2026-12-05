using TallerMecanicoApp.Models;

namespace TallerMecanicoApp.Services.Analisis;

internal static class ServicioReportes
{
    public static ReporteAnalitico Generar(DatosReporte datos, DateOnly desde, DateOnly hasta)
    {
        if (desde > hasta)
        {
            throw new ArgumentException("La fecha inicial no puede ser posterior a la final.");
        }

        List<OrdenServicio> ordenes = datos.Ordenes;
        var recibidas = new List<OrdenServicio>();
        var acumulados = new Dictionary<(string Sistema, string TipoFalla), (int Incidencias, decimal CostoTotal)>();
        decimal total = 0;
        int entregadas = 0;

        // Una pasada por las órdenes, más el costo de recorrer las líneas de cada entrega.
        foreach (OrdenServicio orden in ordenes)
        {
            if (orden.Estado == EstadoOrden.Recibido)
            {
                recibidas.Add(orden);
            }

            if (orden.Estado != EstadoOrden.Entregado || orden.FechaEntrega is not DateTime entrega)
            {
                continue;
            }

            DateOnly fecha = DateOnly.FromDateTime(entrega);
            if (fecha < desde || fecha > hasta)
            {
                continue;
            }

            entregadas++;
            total += orden.CalcularTotal();
            AcumularFallas(orden, acumulados);
        }

        // Solo se ordenan los k grupos. Los empates tienen un orden estable.
        var ranking = acumulados
            .Select(par => new IncidenciaReporte(par.Key.Sistema, par.Key.TipoFalla,
                par.Value.Incidencias, par.Value.CostoTotal))
            .OrderByDescending(falla => falla.Incidencias)
            .ThenByDescending(falla => falla.CostoTotal)
            .ThenBy(falla => falla.Sistema, StringComparer.OrdinalIgnoreCase)
            .ThenBy(falla => falla.TipoFalla, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new ReporteAnalitico(desde, hasta, entregadas, total, entregadas == 0 ? null : total / entregadas,
            ranking, AnalisisPreventivo.GenerarAlertas(datos), ConstruirCola(recibidas, datos.Vehiculos));
    }

    private static void AcumularFallas(OrdenServicio orden,
        Dictionary<(string Sistema, string TipoFalla), (int Incidencias, decimal CostoTotal)> acumulados)
    {
        if (orden.Fallas.Count == 0)
        {
            return;
        }

        // Se agrupan las líneas por ID una vez para evitar recorrerlas por cada falla confirmada.
        var costos = new Dictionary<int, decimal>();
        foreach (LineaManoObra linea in orden.ManoObra)
        {
            if (linea.OrdenFallaId is int id)
            {
                costos[id] = costos.GetValueOrDefault(id) + linea.Costo;
            }
        }

        foreach (LineaRefaccion linea in orden.Refacciones)
        {
            if (linea.OrdenFallaId is int id)
            {
                costos[id] = costos.GetValueOrDefault(id) + linea.Subtotal;
            }
        }

        foreach (DetalleFalla falla in orden.Fallas)
        {
            var clave = falla.ClaveAgrupacion;
            var acumulado = acumulados.GetValueOrDefault(clave);
            acumulados[clave] = (acumulado.Incidencias + 1,
                acumulado.CostoTotal + costos.GetValueOrDefault(falla.OrdenFallaId));
        }
    }

    private static List<TurnoAtencion> ConstruirCola(List<OrdenServicio> recibidas, IReadOnlyList<Vehiculo> vehiculos)
    {
        recibidas.Sort(static (izquierda, derecha) =>
        {
            int porLlegada = izquierda.FechaEntrada.CompareTo(derecha.FechaEntrada);
            return porLlegada != 0 ? porLlegada : izquierda.OrdenId.CompareTo(derecha.OrdenId);
        });

        var placas = vehiculos.ToDictionary(vehiculo => vehiculo.VehiculoId, vehiculo => vehiculo.Placa);
        var cola = new Queue<OrdenServicio>(recibidas.Count);
        foreach (OrdenServicio orden in recibidas)
        {
            cola.Enqueue(orden);
        }

        var turnos = new List<TurnoAtencion>(cola.Count);
        while (cola.TryDequeue(out OrdenServicio? orden))
        {
            string placa = placas.GetValueOrDefault(orden.VehiculoId) ?? $"Vehículo #{orden.VehiculoId}";
            turnos.Add(new TurnoAtencion(turnos.Count + 1, orden.OrdenId, placa, orden.FechaEntrada,
                orden.KilometrajeEntrada, orden.FallaReportada));
        }

        return turnos;
    }
}
