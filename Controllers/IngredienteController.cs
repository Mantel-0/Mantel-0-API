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
        public async Task<ActionResult<IEnumerable<IngredienteDtoOut>>> GetIngredientes()
        {
            IEnumerable<Ingrediente> ingredientes = await _repository.GetAll();
            IEnumerable<IngredienteDtoOut> ingredienteDtoOut = ingredientes.Select(ingrediente => new IngredienteDtoOut
            {
                Id = ingrediente.Id,
                Nombre = ingrediente.Nombre,
                Descripcion = ingrediente.Descripcion,
                Imagen = ingrediente.Imagen,
                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                {
                    Id = alergeno.Id,
                    Nombre = alergeno.Nombre,
                    Descripcion = alergeno.Descripcion,
                }).ToList()
            });

            return Ok(ingredienteDtoOut);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<IngredienteDtoOut>> GetIngrediente(int id)
        {
            Ingrediente ingrediente = await _repository.GetById(id);

            if (ingrediente == null)
            {
                return NotFound($"Error: No se encuentra el ingrediente con id {id}");
            }

            IngredienteDtoOut ingredienteDtoOut = new IngredienteDtoOut
            {
                Id = ingrediente.Id,
                Nombre = ingrediente.Nombre,
                Descripcion = ingrediente.Descripcion,
                Imagen = ingrediente.Imagen,
                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                {
                    Id = alergeno.Id,
                    Nombre = alergeno.Nombre,
                    Descripcion = alergeno.Descripcion,
                }).ToList()
            };

            return Ok(ingredienteDtoOut);
        }

        [HttpPost]
        public async Task<ActionResult<IngredienteDtoOut>> CreateIngrediente(IngredienteDtoIn ingredienteDtoIn)
        {
            Ingrediente nuevoIngrediente = new Ingrediente
            {
                Nombre = ingredienteDtoIn.Nombre,
                Descripcion = ingredienteDtoIn.Descripcion,
                Imagen = ingredienteDtoIn.Imagen,
                Alergenos = ingredienteDtoIn.Alergenos.Select(idAlergeno => new Alergeno
                {
                    Id = idAlergeno
                }).ToList()
            };

            int idIngrediente = await _repository.Add(nuevoIngrediente);

            Ingrediente ingrediente = await _repository.GetById(idIngrediente);

            IngredienteDtoOut ingredienteDtoOut = new IngredienteDtoOut
            {
                Id = idIngrediente,
                Nombre = ingrediente.Nombre,
                Descripcion = ingrediente.Descripcion,
                Imagen = ingrediente.Imagen,
                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                {
                    Id = alergeno.Id,
                    Nombre = alergeno.Nombre,
                    Descripcion = alergeno.Descripcion,
                }).ToList()
            };

            return CreatedAtAction(nameof(GetIngrediente), new { id = idIngrediente }, ingredienteDtoOut);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateIngrediente(int id, IngredienteDtoIn updateIngrediente)
        {
            Ingrediente ingrediente = await _repository.GetById(id);
            if (ingrediente == null)
            {
                return NotFound($"Error: No se encuentra el ingrediente con id {id}");
            }

            ingrediente = new Ingrediente()
            {
                Id = id,
                Nombre = updateIngrediente.Nombre,
                Descripcion = updateIngrediente.Descripcion,
                Imagen = updateIngrediente.Imagen,
                Alergenos = updateIngrediente.Alergenos.Select(idAlergeno => new Alergeno
                {
                    Id = idAlergeno
                }).ToList()
            };

            await _repository.Update(ingrediente);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteIngrediente(int id)
        {
            Ingrediente ingrediente = await _repository.GetById(id);
            if (ingrediente == null)
            {
                return NotFound($"Error: No se encuentra el ingrediente con id {id}");
            }

            await _repository.Delete(id);
            return NoContent();
        }
    }
}