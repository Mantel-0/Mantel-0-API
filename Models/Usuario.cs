namespace Mantel0API.Models;

public abstract class Usuario
{
    public int Id {get; set;}
    public string Email {get; set;}
    public string Password {get; set;}
    public string Telefono {get; set;}
    public DateTime FechaRegistro {get; set;} = DateTime.Now;
}