using System.ComponentModel.DataAnnotations;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class PlatoDtoIn
{
    [Range(1, int.MaxValue)]
    public int UsuarioHosteleria_Id { get; set; }

    [Required(ErrorMessage = "El nombre del plato es obligatorio.")]
    [StringLength(50)]
    public string Nombre { get; set; } = "";

    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "La URL de la imagen del plato es obligatoria.")]
    public string Imagen { get; set; } = "";

    [Range(1, int.MaxValue)]
    public int Cantidad_Inicial { get; set; }

    [EnumDataType(typeof(EstadoEnum), ErrorMessage = "El estado introducido no es válido.")]
    public EstadoEnum Estado { get; set; }

    public List<int> Ingredientes {get; set;} = new List<int>();

    public PlatoDtoIn()
    {

    }

    public PlatoDtoIn(int _usuarioHosteleria_Id, string _nombre, string _descripcion, string _imagen, int _cantidad_Inicial, EstadoEnum _estado)
    {
        this.UsuarioHosteleria_Id = _usuarioHosteleria_Id;
        this.Nombre = _nombre;
        this.Descripcion = _descripcion;
        this.Imagen = _imagen;
        this.Cantidad_Inicial = _cantidad_Inicial;
        this.Estado = _estado;
    }
}