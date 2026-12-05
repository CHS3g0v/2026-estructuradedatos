namespace TallerMecanicoApp.Models;

internal sealed record Cliente(int ClienteId, string Nombre, string? Apellido, string Telefono,
    string? Correo, string? Direccion)
{
    public string NombreCompleto => $"{Nombre} {Apellido}".Trim();
}
