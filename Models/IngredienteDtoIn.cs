using System.ComponentModel.DataAnnotations;

namespace Mantel0API.Models;

public class IngredienteDtoIn
{
    [Required (ErrorMessage = "El nombre del ingrediente es obligatorio")]
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string Imagen { get; set; }

    public List<int> Alergenos {get; set;} = new List<int>();

    public IngredienteDtoIn()
    {
        
    }

    public IngredienteDtoIn(string _nombre, string _descripcion, string _imagen)
    {
        this.Nombre = _nombre;
        this.Descripcion = _descripcion;
        this.Imagen = _imagen;
    }
}