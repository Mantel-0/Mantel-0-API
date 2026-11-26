using System.Security.Cryptography.X509Certificates;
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

        public PlatoController(IPlatoRepository platoRepository)
        {
            _platoRepository = platoRepository;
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
            Plato plato = await _platoRepository.GetByIdAsync(id);

            if (plato == null)
            {
                return NotFound($"Errpr: No se encuentra el plato con id {id}.");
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
        public async Task<ActionResult<PlatoDtoOut>> CreatePlato(PlatoDtoIn platoDtoIn)
        {
            Plato plato = new Plato
            {
                UsuarioHosteleria_Id = platoDtoIn.UsuarioHosteleria_Id,
                Nombre = platoDtoIn.Nombre,
                Descripcion = platoDtoIn.Descripcion,
                Imagen = platoDtoIn.Imagen,
                Cantidad_Inicial = platoDtoIn.Cantidad_Inicial,
                Cantidad_Stock = platoDtoIn.Cantidad_Inicial,
                Fecha_Limite = platoDtoIn.Fecha_Limite,
                Estado = platoDtoIn.Estado
            };

            int idPlato = await _platoRepository.AddAsync(plato);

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

            return CreatedAtAction(nameof(GetPlato), new { id = idPlato }, platoDtoOut);
        }
    }
}