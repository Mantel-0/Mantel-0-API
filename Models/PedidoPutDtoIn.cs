using System.ComponentModel.DataAnnotations;

namespace Mantel0API.Models;

public class PedidoPutDtoIn
{
    public List<LineaPedidoPlato> Lista_PedidoPlato { get; set; }

    public PedidoPutDtoIn()
    {

    }

    public PedidoPutDtoIn(List<LineaPedidoPlato> _lista_PedidoPlato)
    {
        this.Lista_PedidoPlato = _lista_PedidoPlato;
    }
}