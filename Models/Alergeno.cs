namespace Mantel0API.Models;

public class Alergeno
{
    public int Id {get; set;}
    public string Nombre {get; set;}
    public string Descripcion {get; set;}

    public Alergeno()
    {
        
    }

    public Alergeno(int _id, string _nombre, string _descripcion)
    {
        this.Id = _id;
        this.Nombre = _nombre;
        this.Descripcion = _descripcion;
    }
}