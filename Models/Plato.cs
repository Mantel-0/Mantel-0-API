using System.Data.Common;
using Mantel0API.Enums;
using Microsoft.AspNetCore.Identity;

namespace Mantel0Api.Models;

public class Plato
{
    public int Id_Plato { get; set; }
    public int UsuarioHosteleria_Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string Imagen { get; set; }
    public int Cantidad_Inicial { get; set; }
    public int Cantidad_Stock { get; set; }
    public DateTime Fecha_Limite { get; set; }
    public EstadoEnum Estado { get; set; }

    public Plato()
    {
        Fecha_Limite = DateTime.Now.AddDays(1);
        Estado = EstadoEnum.Disponible;
    }

    public Plato(int _usuarioHosteleria_Id, string _nombre, string _descripcion, string _imagen, int _cantidad_Inicial, DateTime _fecha_Limite, EstadoEnum _estado)
    {
        this.UsuarioHosteleria_Id = _usuarioHosteleria_Id;
        this.Nombre = _nombre;
        this.Descripcion = _descripcion;
        this.Imagen = _imagen;
        this.Cantidad_Inicial = _cantidad_Inicial;
        this.Cantidad_Stock = _cantidad_Inicial;
        this.Fecha_Limite = _fecha_Limite;
        this.Estado = _estado;
    }
}