using Mantel0API.Enums;

namespace Mantel0API.Models;

public class Pedido
{
    public int Id_Pedido { get; set; }
    public int UsuarioOrganizacion_Id { get; set; }
    public DateTime Fecha_Hora { get; set; }
    public EstadoPedidoEnum Estado { get; set; }

    public Pedido()
    {
        
    }

    public Pedido(int _id, int _usuarioOrganizacion_Id, DateTime _fecha_Hora, EstadoPedidoEnum _estado)
    {
        this.Id_Pedido = _id;
        this.UsuarioOrganizacion_Id = _usuarioOrganizacion_Id;
        this.Fecha_Hora = _fecha_Hora;
        this.Estado = _estado;
    }
}