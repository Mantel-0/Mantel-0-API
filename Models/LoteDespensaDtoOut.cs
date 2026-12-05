using System.Text.Json.Serialization;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class LoteDespensaDtoOut
{
    public int Id_LoteDespensa { get; set; }
    public HosteleriaDtoOut UsuarioHosteleria {get; set;}
    public IngredienteDtoOut Ingrediente {get; set;}
    public string Nombre { get; set; }
    public int Cantidad_Inicial { get; set; }
    public int Cantidad_Stock { get; set; }
    public DateTime Fecha_Limite { get; set; }
    [JsonIgnore]
    public EstadoLote EnumEstado { get; set; }

    public string Estado => EnumEstado == EstadoLote.Disponible ? "Disponible" 
    : EnumEstado == EstadoLote.Agotado ? "Agotado"
    : "Caducado";
}