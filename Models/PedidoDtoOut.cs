using System.Text.Json.Serialization;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class PedidoDtoOut 
{
    public int Id_Pedido { get; set; }
    public OrganizacionDtoOut UsuarioOrganizacion { get; set; }
    public DateTime Fecha_Hora { get; set; }
    [JsonIgnore]
    public EstadoPedidoEnum EstadoPedidoEnum { get; set; }
    public string EstadoPedidoString => EstadoPedidoEnum == EstadoPedidoEnum.Recibido
    ? "Recibido"
    : EstadoPedidoEnum == EstadoPedidoEnum.EnCurso
    ? "En curso"
    : EstadoPedidoEnum == EstadoPedidoEnum.Preparado
    ? "Preparado"
    : "Enviado";
    public List<LineaPedidoPlatoDtoOut> ListaPedidosPlatos { get; set; } = new List<LineaPedidoPlatoDtoOut>();
    public List<LineaPedidoLoteDtoOut> ListaPedidosLotes {get; set;} = new List<LineaPedidoLoteDtoOut>();
}