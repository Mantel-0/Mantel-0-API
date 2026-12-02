using System.ComponentModel.DataAnnotations;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class PedidoDtoIn
{
    [Required(ErrorMessage = "El id del usuario organización es obligatorio.")]
    public int UsuarioOrganizacion_Id {get; set;}
    [Required(ErrorMessage ="La fecha y hora del pedido es obligatoria.")]
    public DateTime Fecha_Hora { get; set; } = DateTime.Now;
    [EnumDataType(typeof(EstadoPedidoEnum),
    ErrorMessage = "El estado del pedido introducido no es válido.")]
    public EstadoPedidoEnum Estado { get; set; }

    public PedidoDtoIn()
    {
        
    }

    public PedidoDtoIn(int _usuarioOrganizacion_Id, DateTime _fecha_Hora, EstadoPedidoEnum _estado)
    {
        this.UsuarioOrganizacion_Id = _usuarioOrganizacion_Id;
        this.Fecha_Hora = _fecha_Hora;
        this.Estado = _estado;
    }
}