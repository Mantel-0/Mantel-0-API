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
                Nombre = alergeno.Nombre,
                Descripcion = alergeno.Descripcion,
            });

            return Ok(alergenoDtoOut);
        }
    }
}