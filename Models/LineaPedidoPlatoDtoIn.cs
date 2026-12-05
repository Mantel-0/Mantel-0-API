using System.ComponentModel.DataAnnotations;

namespace Mantel0API.Models;

public class LineaPedidoPlatoDtoIn
{
    [Required(ErrorMessage ="El id del plato es obligatorio")]
    public int Plato_Id {get; set;}

    [Required(ErrorMessage = "La cantidad es obligatoria")]
    public int Cantidad {get; set;}

    public LineaPedidoPlatoDtoIn()
    {
        
    }
}