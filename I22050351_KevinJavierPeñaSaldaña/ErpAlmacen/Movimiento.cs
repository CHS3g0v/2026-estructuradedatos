namespace ErpAlmacen;

/// <summary>Representa una entrada o salida de inventario (tabla Movimientos).</summary>
public class Movimiento
{
    public const string Entrada = "ENTRADA";
    public const string Salida = "SALIDA";

    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string Tipo { get; set; } = Entrada;
    public int Cantidad { get; set; }
    public DateTime Fecha { get; set; }

    // Datos del producto, solo para mostrar el historial.
    public string CodigoProducto { get; set; } = "";
    public string NombreProducto { get; set; } = "";
}
