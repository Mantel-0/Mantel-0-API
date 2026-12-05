namespace Mantel0API.Models;

public class LineaPedidoPlatoDtoOut
{
    public List<PlatoDtoOut> ListadoPlatos { get; set; } = new List<PlatoDtoOut>();
    public int Cantidad { get; set; } 
}