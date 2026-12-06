namespace Mantel0API.Models;

public class LineaPedidoLoteDtoOut
{
    public List<LoteDespensaDtoOut> ListadoPlatos { get; set; } = new List<LoteDespensaDtoOut>();
    public int Cantidad { get; set; } 
}