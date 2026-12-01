namespace Mantel0API.Models;

public class Ingrediente
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string Imagen { get; set; }

    public List<Alergeno> Alergenos {get; set;} = new List<Alergeno>();

    public Ingrediente()
    {
        
    }

    public Ingrediente(int _id, string _nombre, string _descripcion, string _imagen)
    {
        this.Id = _id;
        this.Nombre = _nombre;
        this.Descripcion = _descripcion;
        this.Imagen = _imagen;
    }
}