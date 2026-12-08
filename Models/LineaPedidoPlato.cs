namespace Mantel0API.Models;

public class LineaPedidoPlato
{
    public int Pedido_Id { get; set; }
    public int Plato_Id { get; set; }
    public int Cantidad { get; set; }

    public LineaPedidoPlato() {}

    public LineaPedidoPlato (int _pedido_Id, int _plato_Id, int _cantidad)
    {
        this.Pedido_Id = _pedido_Id;
        this.Plato_Id = _plato_Id;
        this.Cantidad = _cantidad;
    }
}