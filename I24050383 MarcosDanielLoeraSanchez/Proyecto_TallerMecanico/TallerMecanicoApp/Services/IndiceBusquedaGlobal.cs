using TallerMecanicoApp.Models;

namespace TallerMecanicoApp.Services;

internal sealed record ResultadoBusqueda(Vehiculo? PorPlaca, Vehiculo? PorVin, IReadOnlyList<Cliente> Clientes)
{
    public bool TieneCoincidencias => PorPlaca is not null || PorVin is not null || Clientes.Count > 0;
}

internal sealed class IndiceBusquedaGlobal
{
    private readonly Dictionary<string, Vehiculo> vehiculosPorClave = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, List<Cliente>> clientesPorTelefono = new(StringComparer.Ordinal);

    public IndiceBusquedaGlobal(IEnumerable<Vehiculo> vehiculos, IEnumerable<Cliente> clientes)
    {
        foreach (Vehiculo vehiculo in vehiculos)
        {
            // Los prefijos separan una placa de un VIN que tenga el mismo texto.
            vehiculosPorClave.Add("placa:" + vehiculo.Placa, vehiculo);
            if (vehiculo.Vin is string vin)
            {
                vehiculosPorClave.Add("vin:" + vin, vehiculo);
            }
        }

        foreach (Cliente cliente in clientes)
        {
            string telefono = NormalizarTelefono(cliente.Telefono);
            if (telefono.Length == 0)
            {
                continue;
            }

            if (!clientesPorTelefono.TryGetValue(telefono, out var coincidencias))
            {
                coincidencias = [];
                clientesPorTelefono.Add(telefono, coincidencias);
            }

            coincidencias.Add(cliente);
        }
    }

    public ResultadoBusqueda Buscar(string consulta)
    {
        string clave = consulta.Trim();
        vehiculosPorClave.TryGetValue("placa:" + clave, out Vehiculo? porPlaca);
        vehiculosPorClave.TryGetValue("vin:" + clave, out Vehiculo? porVin);
        clientesPorTelefono.TryGetValue(NormalizarTelefono(clave), out var clientes);
        return new ResultadoBusqueda(porPlaca, porVin, clientes is null ? [] : clientes.AsReadOnly());
    }

    private static string NormalizarTelefono(string telefono)
    {
        if (telefono.Any(caracter => !char.IsAsciiDigit(caracter) && !char.IsWhiteSpace(caracter)
            && caracter is not ('+' or '-' or '(' or ')' or '.')))
        {
            return "";
        }

        return string.Concat(telefono.Where(char.IsAsciiDigit));
    }
}
