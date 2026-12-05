namespace ErpAlmacen;

/// <summary>Representa un proveedor (tabla Proveedores).</summary>
public class Proveedor
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Correo { get; set; } = "";
}
