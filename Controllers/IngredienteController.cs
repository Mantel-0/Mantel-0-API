using Mantel0API.Models;
using Mantel0API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mantel0API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredienteController : ControllerBase
    {
        private readonly IIngredienteRepository _ingredienteRepository;
        private readonly IAlergenoRepository _alergenoRepository;

        public IngredienteController(IIngredienteRepository ingredienteRepository, IAlergenoRepository alergenoRepository)
        {
            this._ingredienteRepository = ingredienteRepository;
            this._alergenoRepository = alergenoRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IngredienteDtoOut>>> GetIngredientes()
        {
            IEnumerable<Ingrediente> ingredientes = await _ingredienteRepository.GetAll();
            IEnumerable<IngredienteDtoOut> ingredienteDtoOut = ingredientes.Select(ingrediente => new IngredienteDtoOut
            {
                IdIngrediente = ingrediente.Id,
                Nombre = ingrediente.Nombre,
                Descripcion = ingrediente.Descripcion,
                Imagen = ingrediente.Imagen,
                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                {
                    IdAlergeno = alergeno.Id,
                    Nombre = alergeno.Nombre,
                    Descripcion = alergeno.Descripcion,
                }).ToList()
            });

            return Ok(ingredienteDtoOut);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<IngredienteDtoOut>> GetIngrediente(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Error: El ID debe ser mayor que cero");
            }

            Ingrediente ingrediente = await _ingredienteRepository.GetById(id);

            if (ingrediente == null)
            {
                return NotFound($"Error: No se encuentra el ingrediente con id {id}");
            }

            IngredienteDtoOut ingredienteDtoOut = new IngredienteDtoOut
            {
                IdIngrediente = ingrediente.Id,
                Nombre = ingrediente.Nombre,
                Descripcion = ingrediente.Descripcion,
                Imagen = ingrediente.Imagen,
                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                {
                    IdAlergeno = alergeno.Id,
                    Nombre = alergeno.Nombre,
                    Descripcion = alergeno.Descripcion,
                }).ToList()
            };

            return Ok(ingredienteDtoOut);
        }

        [HttpPost]
        public async Task<ActionResult<IngredienteDtoOut>> CreateIngrediente([FromBody] IngredienteDtoIn ingredienteDtoIn)
        {
            if (ingredienteDtoIn == null)
            {
                return BadRequest("Error: Los datos del ingrediente son obligatorios.");
            }

            if (ingredienteDtoIn.Alergenos != null)
            {
                foreach (int idAlergeno in ingredienteDtoIn.Alergenos)
                {
                    if (idAlergeno <= 0)
                    {
                        return BadRequest("Error: El ID del alérgeno debe ser mayor que cero.");
                    }

                    Alergeno alergeno = await _alergenoRepository.GetById(idAlergeno);
                    if (alergeno == null)
                    {
                        return BadRequest($"Error: El alérgeno con id {idAlergeno} no existe.");
                    }
                }
            }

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

            int idIngrediente = await _ingredienteRepository.Add(nuevoIngrediente);

            Ingrediente ingrediente = await _ingredienteRepository.GetById(idIngrediente);

            IngredienteDtoOut ingredienteDtoOut = new IngredienteDtoOut
            {
                IdIngrediente = idIngrediente,
                Nombre = ingrediente.Nombre,
                Descripcion = ingrediente.Descripcion,
                Imagen = ingrediente.Imagen,
                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                {
                    IdAlergeno = alergeno.Id,
                    Nombre = alergeno.Nombre,
                    Descripcion = alergeno.Descripcion,
                }).ToList()
            };

            return CreatedAtAction(nameof(GetIngrediente), new { id = idIngrediente }, ingredienteDtoOut);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateIngrediente(int id, [FromBody] IngredienteDtoIn updateIngrediente)
        {
            if (id <= 0)
            {
                return BadRequest("Error: El ID debe ser mayor que cero");
            }

            Ingrediente ingrediente = await _ingredienteRepository.GetById(id);
            if (ingrediente == null)
            {
                return NotFound($"Error: No se encuentra el ingrediente con id {id}");
            }

            if (updateIngrediente.Alergenos != null)
            {
                foreach (int idAlergeno in updateIngrediente.Alergenos)
                {
                    if (idAlergeno <= 0)
                    {
                        return BadRequest("Error: El ID del alérgeno debe ser mayor que cero.");
                    }

                    Alergeno alergeno = await _alergenoRepository.GetById(idAlergeno);
                    if (alergeno == null)
                    {
                        return BadRequest($"Error: El alérgeno con id {idAlergeno} no existe.");
                    }
                }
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

            await _ingredienteRepository.Update(ingrediente);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteIngrediente(int id)
        {
            Ingrediente ingrediente = await _ingredienteRepository.GetById(id);
            if (ingrediente == null)
            {
                return NotFound($"Error: No se encuentra el ingrediente con id {id}");
            }

            await _ingredienteRepository.Delete(id);
            return NoContent();
        }

        [HttpGet("alergeno/{idAlergeno:int}")]
        public async Task<ActionResult<IEnumerable<IngredienteDtoOut>>> GetIngredientesByAlergeno(int idAlergeno)
        {
            if (idAlergeno <= 0)
            {
                return BadRequest("Error: El ID del alérgeno debe ser mayor que cero.");
            }

            Alergeno alergeno = await _alergenoRepository.GetById(idAlergeno);

            if (alergeno == null)
            {
                return NotFound($"Error: No se encuentra el alérgeno con id {idAlergeno}.");
            }

            IEnumerable<Ingrediente> ingredientes = await _ingredienteRepository.GetByAlergeno(idAlergeno);

            IEnumerable<IngredienteDtoOut> ingredientesDtoOut = ingredientes.Select(ingrediente => new IngredienteDtoOut
            {
                IdIngrediente = ingrediente.Id,
                Nombre = ingrediente.Nombre,
                Descripcion = ingrediente.Descripcion,
                Imagen = ingrediente.Imagen,
                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                {
                    IdAlergeno = alergeno.Id,
                    Nombre = alergeno.Nombre,
                    Descripcion = alergeno.Descripcion
                }).ToList()
            });

            return Ok(ingredientesDtoOut);
        }

        [HttpGet("filtrar")]
        public async Task<ActionResult<IEnumerable<IngredienteDtoOut>>> FiltrarIngredientes([FromQuery] string? nombre, [FromQuery] string? alergeno)
        {
            IEnumerable<Ingrediente> ingredientes = await _ingredienteRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                ingredientes = ingredientes.Where(ingrediente => ingrediente.Nombre != null && ingrediente.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(alergeno))
            {
                ingredientes = ingredientes.Where(ingrediente => ingrediente.Alergenos.Any(a => a.Nombre != null && a.Nombre.Contains(alergeno, StringComparison.OrdinalIgnoreCase)));
            }

            IEnumerable<IngredienteDtoOut> resultado = ingredientes.Select(ingrediente => new IngredienteDtoOut
            {
                IdIngrediente = ingrediente.Id,
                Nombre = ingrediente.Nombre,
                Descripcion = ingrediente.Descripcion,
                Imagen = ingrediente.Imagen,
                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                {
                    IdAlergeno = alergeno.Id,
                    Nombre = alergeno.Nombre,
                    Descripcion = alergeno.Descripcion
                }).ToList()
            });

            return Ok(resultado);
        }
    }
}