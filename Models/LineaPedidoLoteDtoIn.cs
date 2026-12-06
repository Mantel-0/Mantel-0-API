using System.ComponentModel.DataAnnotations;

namespace Mantel0API.Models;

public class LineaPedidoLoteDtoIn
{
    [Required(ErrorMessage ="El id del lote de la despensa es obligatorio")]
    public int LoteDespensa_Id { get; set; }
    
    [Required(ErrorMessage = "La cantidad es obligatoria")]
    public int Cantidad { get; set; }

    public LineaPedidoLoteDtoIn() {}

    public LineaPedidoLoteDtoIn (int _plato_Id, int _cantidad)
    {
        this.LoteDespensa_Id = _plato_Id;
        this.Cantidad = _cantidad;
    }
}