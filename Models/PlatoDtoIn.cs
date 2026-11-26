using System.ComponentModel.DataAnnotations;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class PlatoDtoIn
{
    [Required(ErrorMessage = "El Id del usuario hosteleria es obligatorio.")]
    [Range(1, int.MaxValue)]
    public int UsuarioHosteleria_Id { get; set; }

    [Required(ErrorMessage = "El nombre del plato es obligatorio.")]
    [StringLength(50)]
    public string Nombre { get; set; } = "";

    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "La URL de la imagen del plato es obligatoria.")]
    public string Imagen { get; set; } = "";

    [Required(ErrorMessage = "El valor de la cantidad inicial es obligatorio.")]
    [Range(1, int.MaxValue)]
    public int Cantidad_Inicial { get; set; }

    [Required(ErrorMessage = "La fecha límite de consumo del plato es obligatoria.")]
    public DateTime Fecha_Limite { get; set; }

    [Required(ErrorMessage = "El estado en el que se encuentra el plato es obligatorio.")]
    [EnumDataType(typeof(EstadoEnum), ErrorMessage = "El estado introducido no es válido.")]
    public EstadoEnum Estado { get; set; }

    public PlatoDtoIn()
    {

    }

    public PlatoDtoIn(int _usuarioHosteleria_Id, string _nombre, string _descripcion, string _imagen, int _cantidad_Inicial, DateTime _fecha_Limite, EstadoEnum _estado)
    {
        this.UsuarioHosteleria_Id = _usuarioHosteleria_Id;
        this.Nombre = _nombre;
        this.Descripcion = _descripcion;
        this.Imagen = _imagen;
        this.Cantidad_Inicial = _cantidad_Inicial;
        this.Fecha_Limite = _fecha_Limite;
        this.Estado = _estado;
    }
}