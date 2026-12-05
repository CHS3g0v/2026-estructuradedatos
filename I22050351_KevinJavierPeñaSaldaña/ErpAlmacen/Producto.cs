namespace ErpAlmacen;

/// <summary>Representa un producto del almacén (tabla Productos).</summary>
public class Producto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public int Existencias { get; set; }

    // Proveedor asociado (opcional). ProveedorNombre solo sirve para mostrar en pantalla.
    public int? ProveedorId { get; set; }
    public string? ProveedorNombre { get; set; }
}
