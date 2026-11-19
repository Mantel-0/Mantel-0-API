using System.ComponentModel.DataAnnotations;

namespace Mantel0API.Models;

public class AlergenoDtoIn
{
    [Required(ErrorMessage = "El nombre del alérgeno es obligatorio")]
    public string Nombre {get; set;}
    public string Descripcion {get; set;}

    public AlergenoDtoIn()
    {
        
    }

    public AlergenoDtoIn(string _nombre, string _descripcion)
    {
        this.Nombre = _nombre;
        this.Descripcion = _descripcion;
    }
}