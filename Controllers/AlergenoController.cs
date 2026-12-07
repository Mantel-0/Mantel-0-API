using Mantel0API.Models;
using Mantel0API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mantel0API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlergenoController : ControllerBase
    {
        private static List<Alergeno> alergenos = new List<Alergeno>();

        private readonly IAlergenoRepository _repository;
        public AlergenoController(IAlergenoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlergenoDtoOut>>> GetAlergenos()
        {
            IEnumerable<Alergeno> alergenos = await _repository.GetAll();
            IEnumerable<AlergenoDtoOut> alergenoDtoOut = alergenos.Select(alergeno => new AlergenoDtoOut
            {
                IdAlergeno = alergeno.Id,
                Nombre = alergeno.Nombre,
                Descripcion = alergeno.Descripcion,
            });

            return Ok(alergenoDtoOut);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AlergenoDtoOut>> GetAlergeno(int id)
        {
            Alergeno alergeno = await _repository.GetById(id);
            if (alergeno == null)
            {
                return NotFound($"Error: No se encuentra el alérgeno con id {id}");
            }

            AlergenoDtoOut alergenoDtoOut = new AlergenoDtoOut
            {
                IdAlergeno = alergeno.Id,
                Nombre = alergeno.Nombre,
                Descripcion = alergeno.Descripcion
            };

            return Ok(alergenoDtoOut);
        }

        [HttpPost]
        public async Task<ActionResult<AlergenoDtoOut>> CreateAlergeno(AlergenoDtoIn alergenoDtoIn)
        {
            Alergeno alergeno = new Alergeno()
            {
                Nombre = alergenoDtoIn.Nombre,
                Descripcion = alergenoDtoIn.Descripcion
            };

            int idAlergeno = await _repository.Add(alergeno);

            AlergenoDtoOut alergenoDtoOut = new AlergenoDtoOut
            {
                IdAlergeno = idAlergeno,
                Nombre = alergeno.Nombre,
                Descripcion = alergeno.Descripcion
            };

            return CreatedAtAction(nameof(GetAlergeno), new { id = idAlergeno }, alergenoDtoOut);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateAlergeno(int id, AlergenoDtoIn updateAlergeno)
        {
            var exitingAlergeno = await _repository.GetById(id);
            if (exitingAlergeno == null)
            {
                return NotFound($"Error: No se encuentra el alérgeno con el id {id}");
            }

            exitingAlergeno.Nombre = updateAlergeno.Nombre;
            exitingAlergeno.Descripcion = updateAlergeno.Descripcion;

            await _repository.Update(exitingAlergeno);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteAlergeno(int id)
        {
            var alergeno = await _repository.GetById(id);

            if (alergeno == null)
            {
                return NotFound($"Error: No se encuentra el alérgeno con el id {id}");
            }

            await _repository.Delete(id);
            return NoContent();
        }

        [HttpPost("Inicializar")]
        public async Task<ActionResult> InicializarDatos()
        {
            await _repository.InicializarDatos();
            return Ok("Datos inicializados correctamente");
        }
    }
}