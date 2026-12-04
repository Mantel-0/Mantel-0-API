using Mantel0API.Enums;

namespace Mantel0API.Models;

public class LoteDespensaDtoIn
{
    public int Hosteleria_Id {get; set;}
    public int Ingrediente_Id {get; set;}
    public string Nombre {get; set;}
    public int Cantidad_Inicial {get; set;}
    public DateTime Fecha_Limite{get; set;}
    public LoteDespensaDtoIn()
    {
        
    }
}