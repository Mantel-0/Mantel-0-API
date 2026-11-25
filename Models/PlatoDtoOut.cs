using System.ComponentModel.DataAnnotations;

namespace Mantel0API.Models;

public class PlatoDtoOut
{
    public int Id_Plato { get; set; }
    public int UsuarioHosteleria_Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string Imagen { get; set; }
    public int Cantidad_Inicial { get; set; }
    public int Cantidad_Stock { get; set; }
    public DateTime Fecha_Limite { get; set; }
    public Estado Estado { get; set; }
}