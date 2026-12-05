namespace Mantel0API.Models;

public class PedidoPutDtoIn
{
    public List<LineaPedidoPlatoDtoIn> Lista_PedidoPlato { get; set; }

    public PedidoPutDtoIn()
    {

    }

    public PedidoPutDtoIn(List<LineaPedidoPlatoDtoIn> _lista_PedidoPlato)
    {
        this.Lista_PedidoPlato = _lista_PedidoPlato;
    }
}