using Mantel0API.Enums;

namespace Mantel0API.Models;

public class LoteDespensa
{
    public int Id_LoteDespensa {get; set;}
    public int Hosteleria_Id {get; set;}
    public HosteleriaDtoOut UsuarioHosteleria {get; set;}
    public int Ingrediente_Id {get; set;}
    //public IngredienteDtoOut Ingrediente {get; set;}
    public string Nombre {get; set;}
    public int Cantidad_Inicial {get; set;}
    public int Cantidad_Stock {get; set;}
    public DateTime Fecha_Limite {get; set;}
    public EstadoLote Estado {get; set;}

    public LoteDespensa()
    {
        
    }
}