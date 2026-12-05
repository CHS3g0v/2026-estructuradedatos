namespace TallerMecanicoApp.Models;

internal sealed record PedidoRefaccion
{
    public PedidoRefaccion(int folio, int? refaccionId, string codigo, string nombre, string? marca,
        string categoria, decimal precioEstimado, int cantidad, string proveedor, DateTime fecha, int? ordenId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(folio);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);
        ArgumentOutOfRangeException.ThrowIfNegative(precioEstimado);
        ArgumentException.ThrowIfNullOrWhiteSpace(codigo);
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        ArgumentException.ThrowIfNullOrWhiteSpace(categoria);
        ArgumentException.ThrowIfNullOrWhiteSpace(proveedor);
        if (refaccionId is int id)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        }
        else
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(marca);
        }

        Folio = folio;
        RefaccionId = refaccionId;
        Codigo = codigo.Trim().ToUpperInvariant();
        Nombre = nombre.Trim();
        Marca = marca?.Trim();
        Categoria = refaccionId.HasValue ? categoria.Trim() : CategoriasRefaccion.Validar(categoria);
        PrecioEstimado = precioEstimado;
        Cantidad = cantidad;
        Proveedor = proveedor.Trim();
        Fecha = fecha;
        OrdenId = ordenId;

        if (Codigo.Length > 50 || DescripcionInventario.Length > 160 || Categoria.Length > 80)
        {
            throw new ArgumentException("El SKU admite hasta 50 caracteres y la descripción con marca hasta 160.");
        }
    }

    public int Folio { get; }
    public int? RefaccionId { get; }
    public string Codigo { get; }
    public string Nombre { get; }
    public string? Marca { get; }
    public string Categoria { get; }
    public decimal PrecioEstimado { get; }
    public int Cantidad { get; }
    public string Proveedor { get; }
    public DateTime Fecha { get; }
    public int? OrdenId { get; }

    public string DescripcionInventario => string.IsNullOrWhiteSpace(Marca) ? Nombre : $"{Nombre} · {Marca}";
}
