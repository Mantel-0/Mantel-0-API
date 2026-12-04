using Mantel0API.Enums;

namespace Mantel0API.Models;

public class Pedido
{
    public int Id_Pedido { get; set; }
    public Organizacion UsuarioOrganizacion { get; set; }
    public DateTime Fecha_Hora { get; set; }
    public EstadoPedidoEnum Estado { get; set; }
    public List<LineaPedidoPlato> ListaPedidosPlatos { get; set; } = new List<LineaPedidoPlato>();

    public Pedido()
    {
        
    }

    public Pedido(int _id, Organizacion _usuarioOrganizacion, DateTime _fecha_Hora, EstadoPedidoEnum _estado, List<LineaPedidoPlato> _listaPedidosPlatos)
    {
        this.Id_Pedido = _id;
        this.UsuarioOrganizacion = _usuarioOrganizacion;
        this.Fecha_Hora = _fecha_Hora;
        this.Estado = _estado;
        this.ListaPedidosPlatos = _listaPedidosPlatos;
    }
}