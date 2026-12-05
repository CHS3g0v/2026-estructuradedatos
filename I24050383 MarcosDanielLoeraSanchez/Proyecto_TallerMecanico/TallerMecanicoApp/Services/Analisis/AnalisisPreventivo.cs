using TallerMecanicoApp.Models;

namespace TallerMecanicoApp.Services.Analisis;

internal static class AnalisisPreventivo
{
    public static Dictionary<int, List<ServicioRealizado>> IndexarHistorial(IEnumerable<ServicioRealizado> historial)
    {
        var indice = new Dictionary<int, List<ServicioRealizado>>();
        foreach (ServicioRealizado servicio in historial)
        {
            if (!indice.TryGetValue(servicio.VehiculoId, out var servicios))
            {
                servicios = new List<ServicioRealizado>();
                indice.Add(servicio.VehiculoId, servicios);
            }

            servicios.Add(servicio);
        }

        return indice;
    }

    public static List<AlertaReporte> GenerarAlertas(DatosReporte datos)
    {
        Dictionary<int, List<ServicioRealizado>> historialPorVehiculo = IndexarHistorial(datos.Historial);
        var lecturas = ObtenerUltimasLecturas(datos);
        var reglasPorModelo = datos.Reglas.ToLookup(regla => ClaveModelo(regla.Marca, regla.Modelo));
        var alertas = new List<AlertaReporte>();

        foreach (Vehiculo vehiculo in datos.Vehiculos)
        {
            if (vehiculo.Modelo is not string modelo || !lecturas.TryGetValue(vehiculo.VehiculoId, out var lectura))
            {
                continue;
            }

            List<ReglaMantenimiento> reglas = reglasPorModelo[ClaveModelo(vehiculo.Marca, modelo)].ToList();
            if (reglas.Count == 0)
            {
                continue;
            }

            // Acceso promedio O(1) al historial de esta unidad.
            historialPorVehiculo.TryGetValue(vehiculo.VehiculoId, out var historial);
            var ultimoPorRegla = ObtenerUltimoPorRegla(historial ?? []);
            var objetivos = new Dictionary<int, long>(reglas.Count);
            foreach (ReglaMantenimiento regla in reglas)
            {
                objetivos[regla.MantenimientoId] = ultimoPorRegla.TryGetValue(regla.MantenimientoId, out var servicio)
                    ? servicio.CalcularProximoKilometraje(regla)
                    : regla.CalcularKilometrajeObjetivo(0);
            }

            // El umbral incluye el último servicio. Ordenar solo por intervalo daría un orden incorrecto.
            reglas.Sort((izquierda, derecha) =>
                objetivos[izquierda.MantenimientoId].CompareTo(objetivos[derecha.MantenimientoId]));
            long limite = (long)lectura.Kilometraje + ServicioMantenimientoPreventivo.MargenAvisoKm;
            int cantidadAplicable = BinarySearch(reglas, objetivos, limite);
            for (int i = 0; i < cantidadAplicable; i++)
            {
                ReglaMantenimiento regla = reglas[i];
                alertas.Add(new AlertaReporte(vehiculo.VehiculoId, vehiculo.Placa, regla, lectura.Kilometraje,
                    objetivos[regla.MantenimientoId], ultimoPorRegla.ContainsKey(regla.MantenimientoId)));
            }
        }

        return alertas.OrderBy(alerta => alerta.KilometrosRestantes)
            .ThenBy(alerta => alerta.Placa, StringComparer.OrdinalIgnoreCase)
            .ThenBy(alerta => alerta.Regla.MantenimientoId)
            .ToList();
    }

    // Límite superior en O(log m). Incluye todas las reglas que empatan con el corte.
    private static int BinarySearch(List<ReglaMantenimiento> ordenadas, Dictionary<int, long> objetivos, long limite)
    {
        int inicio = 0;
        int fin = ordenadas.Count;
        while (inicio < fin)
        {
            int medio = inicio + (fin - inicio) / 2;
            if (objetivos[ordenadas[medio].MantenimientoId] <= limite)
            {
                inicio = medio + 1;
            }
            else
            {
                fin = medio;
            }
        }

        return inicio;
    }

    private static Dictionary<int, ServicioRealizado> ObtenerUltimoPorRegla(List<ServicioRealizado> historial)
    {
        var ultimo = new Dictionary<int, ServicioRealizado>();
        foreach (ServicioRealizado servicio in historial)
        {
            if (!ultimo.TryGetValue(servicio.MantenimientoId, out var anterior) ||
                servicio.FechaServicio > anterior.FechaServicio ||
                (servicio.FechaServicio == anterior.FechaServicio &&
                 servicio.MantenimientoRealizadoId > anterior.MantenimientoRealizadoId))
            {
                ultimo[servicio.MantenimientoId] = servicio;
            }
        }

        return ultimo;
    }

    private static Dictionary<int, (DateTime Fecha, int Kilometraje)> ObtenerUltimasLecturas(DatosReporte datos)
    {
        var lecturas = new Dictionary<int, (DateTime Fecha, int Kilometraje)>();

        void Registrar(int vehiculoId, DateTime fecha, int kilometraje)
        {
            if (!lecturas.TryGetValue(vehiculoId, out var anterior) || fecha > anterior.Fecha ||
                (fecha == anterior.Fecha && kilometraje > anterior.Kilometraje))
            {
                lecturas[vehiculoId] = (fecha, kilometraje);
            }
        }

        foreach (OrdenServicio orden in datos.Ordenes)
        {
            Registrar(orden.VehiculoId, orden.FechaEntrada, orden.KilometrajeEntrada);
        }

        foreach (ServicioRealizado servicio in datos.Historial)
        {
            Registrar(servicio.VehiculoId, servicio.FechaServicio, servicio.KilometrajeServicio);
        }

        return lecturas;
    }

    private static (string Marca, string Modelo) ClaveModelo(string marca, string modelo) =>
        (marca.ToUpperInvariant(), modelo.ToUpperInvariant());
}
