namespace Mantel0API.Models;

public class LineaPedidoLote
{
    public int Pedido_Id { get; set; }
    public int LoteDespensa_Id { get; set; }
    public int Cantidad { get; set; }

    public LineaPedidoLote() {}

    public LineaPedidoLote (int _pedido_Id, int _plato_Id, int _cantidad)
    {
        this.Pedido_Id = _pedido_Id;
        this.LoteDespensa_Id = _plato_Id;
        this.Cantidad = _cantidad;
    }
}