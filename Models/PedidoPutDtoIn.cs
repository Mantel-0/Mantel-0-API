namespace Mantel0API.Models;

public class PedidoPutDtoIn
{
    public List<LineaPedidoPlatoDtoIn> Lista_PedidoPlato { get; set; }
    public List<LineaPedidoLoteDtoIn> Lista_PedidoLote { get; set; }

    public PedidoPutDtoIn()
    {

    }

    public PedidoPutDtoIn(List<LineaPedidoPlatoDtoIn> _lista_PedidoPlato, List<LineaPedidoLoteDtoIn> _lista_PedidoLote)
    {
        this.Lista_PedidoPlato = _lista_PedidoPlato;
        this.Lista_PedidoLote = _lista_PedidoLote;
    }
}