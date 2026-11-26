using Mantel0API.Enums;
using Mantel0API.Models;
using Mantel0API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mantel0API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class PlatoController : ControllerBase
    {
        private readonly IPlatoRepository _platoRepository;
        private readonly IHosteleriaRepository _hosteleriaRepository;

        public PlatoController(IPlatoRepository platoRepository, IHosteleriaRepository hosteleriaRepository)
        {
            _platoRepository = platoRepository;
            _hosteleriaRepository = hosteleriaRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlatoDtoOut>>> GetAllPlatos()
        {
            IEnumerable<Plato> platos = await _platoRepository.GetAllAsync();

            IEnumerable<PlatoDtoOut> platosDtoOut = platos.Select(plato => new PlatoDtoOut
            {
                Id_Plato = plato.Id_Plato,
                UsuarioHosteleria_Id = plato.UsuarioHosteleria_Id,
                Nombre = plato.Nombre,
                Descripcion = plato.Descripcion,
                Imagen = plato.Imagen,
                Cantidad_Inicial = plato.Cantidad_Inicial,
                Cantidad_Stock = plato.Cantidad_Stock,
                Fecha_Limite = plato.Fecha_Limite,
                EstadoEnum = plato.Estado
            });

            return Ok(platosDtoOut);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PlatoDtoOut>> GetPlato(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID debe ser mayor que cero.");
            }

            Plato plato = await _platoRepository.GetByIdAsync(id);

            if (plato == null)
            {
                return NotFound($"Error: No se encuentra el plato con id {id}.");
            }

            PlatoDtoOut platoDtoOut = new PlatoDtoOut
            {
                Id_Plato = plato.Id_Plato,
                UsuarioHosteleria_Id = plato.UsuarioHosteleria_Id,
                Nombre = plato.Nombre,
                Descripcion = plato.Descripcion,
                Imagen = plato.Imagen,
                Cantidad_Inicial = plato.Cantidad_Inicial,
                Cantidad_Stock = plato.Cantidad_Stock,
                Fecha_Limite = plato.Fecha_Limite,
                EstadoEnum = plato.Estado
            };

            return Ok(platoDtoOut);
        }

        [HttpPost]
        public async Task<ActionResult<PlatoDtoOut>> CreatePlato([FromBody] PlatoDtoIn platoDtoIn)
        {
            if (platoDtoIn.Fecha_Limite < DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest("La fecha límite no puede ser anterior a la fecha actual.");
            }

            bool existeHosteleria = await _hosteleriaRepository.ExisteHosteleriaAsync(platoDtoIn.UsuarioHosteleria_Id);

            if (!existeHosteleria)
            {
                return BadRequest($"Error: la hosteleria con id {platoDtoIn.UsuarioHosteleria_Id} no existe en nuestra base de datos.");
            }

            DateOnly fecha = platoDtoIn.Fecha_Limite;
            if (platoDtoIn.Estado == EstadoEnum.Disponible)
            {
                fecha = platoDtoIn.Fecha_Limite.AddDays(1);
            }
            else if (platoDtoIn.Estado == EstadoEnum.Congelado)
            {
                fecha = platoDtoIn.Fecha_Limite.AddDays(3);
            }

            Plato plato = new Plato
            {
                UsuarioHosteleria_Id = platoDtoIn.UsuarioHosteleria_Id,
                Nombre = platoDtoIn.Nombre,
                Descripcion = platoDtoIn.Descripcion,
                Imagen = platoDtoIn.Imagen,
                Cantidad_Inicial = platoDtoIn.Cantidad_Inicial,
                Cantidad_Stock = platoDtoIn.Cantidad_Inicial,
                Fecha_Limite = fecha,
                Estado = platoDtoIn.Estado
            };

            int idPlato = await _platoRepository.AddAsync(plato);

            PlatoDtoOut platoDtoOut = new PlatoDtoOut
            {
                Id_Plato = idPlato,
                UsuarioHosteleria_Id = plato.UsuarioHosteleria_Id,
                Nombre = plato.Nombre,
                Descripcion = plato.Descripcion,
                Imagen = plato.Imagen,
                Cantidad_Inicial = plato.Cantidad_Inicial,
                Cantidad_Stock = plato.Cantidad_Stock,
                Fecha_Limite = plato.Fecha_Limite,
                EstadoEnum = plato.Estado
            };

            return CreatedAtAction(nameof(GetPlato), new { id = idPlato }, platoDtoOut);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdatePlato(int id, [FromBody] PlatoDtoIn platoDtoIn)
        {
            if (platoDtoIn.Fecha_Limite < DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest("La fecha límite no puede ser anterior a la fecha actual.");
            }


            bool existeHosteleria = await _hosteleriaRepository.ExisteHosteleriaAsync(platoDtoIn.UsuarioHosteleria_Id);

            if (!existeHosteleria)
            {
                return BadRequest($"Error: la hosteleria con id {platoDtoIn.UsuarioHosteleria_Id} no existe en nuestra base de datos.");
            }

            if (id <= 0)
            {
                return BadRequest("El ID debe ser mayor que cero.");
            }

            Plato existingPlato = await _platoRepository.GetByIdAsync(id);

            if (existingPlato == null)
            {
                return NotFound($"Error: No se encuentra un plato con id {id}.");
            }

            existingPlato.UsuarioHosteleria_Id = platoDtoIn.UsuarioHosteleria_Id;
            existingPlato.Nombre = platoDtoIn.Nombre;
            existingPlato.Descripcion = platoDtoIn.Descripcion;
            existingPlato.Imagen = platoDtoIn.Imagen;
            existingPlato.Cantidad_Inicial = platoDtoIn.Cantidad_Inicial;

            DateOnly fecha = platoDtoIn.Fecha_Limite;
            if (platoDtoIn.Estado == EstadoEnum.Disponible)
            {
                fecha = platoDtoIn.Fecha_Limite.AddDays(1);
            }
            else if (platoDtoIn.Estado == EstadoEnum.Congelado)
            {
                fecha = platoDtoIn.Fecha_Limite.AddDays(3);
            }
            
            existingPlato.Fecha_Limite = fecha;
            existingPlato.Estado = platoDtoIn.Estado;

            await _platoRepository.UpdateAsync(existingPlato);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeletePlato(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID debe ser mayor que cero.");
            }

            Plato plato = await _platoRepository.GetByIdAsync(id);

            if (plato == null)
            {
                return NotFound($"Error: No se encuentra un plato con id {id}.");
            }

            await _platoRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}