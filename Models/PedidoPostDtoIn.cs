using System.ComponentModel.DataAnnotations;

namespace Mantel0API.Models;

public class PedidoPostDtoIn
{
    [Required(ErrorMessage = "El id del usuario organización es obligatorio.")]
    public int UsuarioOrganizacion_Id { get; set; }
    public List<LineaPedidoPlato> Lista_PedidoPlato { get; set; } = new List<LineaPedidoPlato>();

    public PedidoPostDtoIn()
    {
    }

    public PedidoPostDtoIn(int _usuarioOrganizacion_Id, List<LineaPedidoPlato> _lista_PedidoPlato)
    {
        this.UsuarioOrganizacion_Id = _usuarioOrganizacion_Id;
        this.Lista_PedidoPlato = _lista_PedidoPlato;
    }
}