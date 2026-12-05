using TallerMecanicoApp.Models;
using TallerMecanicoApp.Repositories;

namespace TallerMecanicoApp.Services;

internal sealed record RecepcionPedido(PedidoRefaccion Pedido, int RefaccionId);

internal sealed class ColaPedidosRefacciones
{
    private readonly InventarioRepository inventario = new();
    private readonly Queue<PedidoRefaccion> pendientes = new();
    private readonly object sincronizacion = new();
    private int ultimoFolio;

    public static ColaPedidosRefacciones Compartida { get; } = new();

    public PedidoRefaccion Encolar(int? refaccionId, string codigo, string nombre, string? marca,
        string categoria, decimal precioEstimado, int cantidad, string proveedor, int? ordenId)
    {
        if (!ComandosSql.EsImporteValido(precioEstimado))
        {
            throw new ArgumentOutOfRangeException(nameof(precioEstimado), "El precio estimado debe ser no negativo y tener hasta dos decimales.");
        }

        lock (sincronizacion)
        {
            var pedido = new PedidoRefaccion(checked(ultimoFolio + 1), refaccionId, codigo, nombre, marca,
                categoria, precioEstimado, cantidad, proveedor, DateTime.Now, ordenId);
            pendientes.Enqueue(pedido);
            ultimoFolio = pedido.Folio;
            return pedido;
        }
    }

    public IReadOnlyList<PedidoRefaccion> ObtenerPendientes()
    {
        lock (sincronizacion)
        {
            return pendientes.ToArray();
        }
    }

    public RecepcionPedido? RecibirSiguiente()
    {
        lock (sincronizacion)
        {
            if (!pendientes.TryPeek(out var siguiente))
            {
                return null;
            }

            // Si SQL Server falla, el pedido sigue en la cabecera y puede reintentarse.
            int refaccionId = inventario.RecibirPedido(siguiente);
            return new RecepcionPedido(pendientes.Dequeue(), refaccionId);
        }
    }
}
