using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class PlatoDtoOut
{
    public int Id_Plato { get; set; }
    public int UsuarioHosteleria_Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string Imagen { get; set; } = "";
    public int Cantidad_Inicial { get; set; }
    public int Cantidad_Stock { get; set; }
    public DateOnly Fecha_Limite { get; set; }
    [JsonIgnore]
    public EstadoEnum EstadoEnum { get; set; }
    public string Estado => EstadoEnum == EstadoEnum.Disponible
    ? "Disponible"
    : EstadoEnum == EstadoEnum.Congelado
    ? "Congelado"
    : "Agotado";

    public List<IngredienteDtoOut> Ingredientes { get; set; } = new List<IngredienteDtoOut>();
}