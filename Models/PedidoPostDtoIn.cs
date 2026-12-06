using System.ComponentModel.DataAnnotations;

namespace Mantel0API.Models;

public class PedidoPostDtoIn
{
    [Required(ErrorMessage = "El id del usuario organización es obligatorio.")]
    public int UsuarioOrganizacion_Id { get; set; }
    public List<LineaPedidoPlatoDtoIn> Lista_PedidoPlato { get; set; } = new List<LineaPedidoPlatoDtoIn>();
    public List<LineaPedidoLoteDtoIn> Lista_PedidoLote {get; set;} = new List<LineaPedidoLoteDtoIn>();

    public PedidoPostDtoIn()
    {
    }

    public PedidoPostDtoIn(int _usuarioOrganizacion_Id, List<LineaPedidoPlatoDtoIn> _lista_PedidoPlato, List<LineaPedidoLoteDtoIn> _lista_PedidoLote)
    {
        this.UsuarioOrganizacion_Id = _usuarioOrganizacion_Id;
        this.Lista_PedidoPlato = _lista_PedidoPlato;
        this.Lista_PedidoLote = _lista_PedidoLote;
    }
}