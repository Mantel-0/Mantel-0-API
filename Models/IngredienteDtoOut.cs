namespace Mantel0API.Models;

public class IngredienteDtoOut
{
    public int IdIngrediente { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string Imagen { get; set; }

    public List<AlergenoDtoOut> Alergenos { get; set; } = new List<AlergenoDtoOut>();
}