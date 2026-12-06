using System.ComponentModel.DataAnnotations;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class LoteDespensaDtoIn
{
    [Required(ErrorMessage = "El id de un establecimiento de hosteleria es obligatorio.")]
    public int Hosteleria_Id {get; set;}
    [Required(ErrorMessage = "El id del ingrediente es obligatorio.")]
    public int Ingrediente_Id {get; set;}
    [Required(ErrorMessage = "El nombre del lote es obligatorio.")]
    public string Nombre {get; set;}
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad inicial debe ser mayor que 0.")]
    public int Cantidad_Inicial {get; set;}
    [Required(ErrorMessage ="Es obligatorio declarar la fecha de caducidad del lote.")]
    public DateTime Fecha_Limite{get; set;}
    public LoteDespensaDtoIn()
    {
        
    }
}