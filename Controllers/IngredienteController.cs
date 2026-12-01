using Mantel0API.Models;
using Mantel0API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mantel0API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredienteController : ControllerBase
    {
        private static List<Ingrediente> ingredientes = new List<Ingrediente>();

        private readonly IIngredienteRepository _repository;

        public IngredienteController(IIngredienteRepository repository)
        {
            _repository = repository; 
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ingrediente>>> GetIngredientes()
        {
            IEnumerable<Ingrediente> ingredientes = await _repository.GetAll();
            IEnumerable<IngredienteDtoOut> ingredienteDtoOut = ingredientes.Select(ingrediente => new IngredienteDtoOut
            {
                Id = ingrediente.Id,
                Nombre = ingrediente.Nombre,
                Descripcion = ingrediente.Descripcion,
                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                {
                    Id = alergeno.Id,
                    Nombre = alergeno.Nombre,
                    Descripcion = alergeno.Descripcion,
                }).ToList()
            });

            return Ok(ingredienteDtoOut);
        }
        
    }
}