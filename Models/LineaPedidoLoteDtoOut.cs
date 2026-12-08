namespace Mantel0API.Models;

public class LineaPedidoLoteDtoOut
{
    public List<LoteDespensaDtoOut> ListadoLotesDespensa { get; set; } = new List<LoteDespensaDtoOut>();
    public int Cantidad { get; set; } 
}