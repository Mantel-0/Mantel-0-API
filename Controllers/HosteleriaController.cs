using Mantel0API.Models;
using Mantel0API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mantel0API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class HosteleriaController : ControllerBase
    {
        private readonly IHosteleriaRepository _hosteleriaRepository;

        public HosteleriaController(IHosteleriaRepository hosteleriaRepository)
        {
            _hosteleriaRepository = hosteleriaRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<Hosteleria>>> GetAllHostelerias()
        {
            List<Hosteleria> hosteleriaList = await _hosteleriaRepository.GetAllAsync();
            
            return Ok(hosteleriaList);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Hosteleria>> GetByIdHosteleria(int id)
        {
            Hosteleria hosteleria = await _hosteleriaRepository.GetByIdAsync(id);
            
            if (hosteleria == null)
            {
                return NotFound($"Error: No se encuentra el establecimiento con id {id}");
            }
            
            return Ok(hosteleria);
        }

        [HttpPost]
        public async Task<ActionResult<Hosteleria>> CreateHosteleria(Hosteleria hosteleria)
        {
            int idHosteleria = await _hosteleriaRepository.AddAsync(hosteleria);
            
            return CreatedAtAction(nameof(GetByIdHosteleria), new { id = idHosteleria }, hosteleria);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateHosteleria(int id, Hosteleria updateHosteleria)
        {
            if (id != updateHosteleria.Id_Usuario)
            {
                return BadRequest("Error: El id del establecimiento no coincide con el id de la URL.");
            }

            var existingHosteleria = await _hosteleriaRepository.GetByIdAsync(id);
            
            if (existingHosteleria == null)
            {
                return NotFound($"Error: No se encuentra el establecimiento con id {id}.");
            }

            existingHosteleria.Email = updateHosteleria.Email;
            existingHosteleria.Password = updateHosteleria.Password;
            existingHosteleria.Telefono = updateHosteleria.Telefono;
            existingHosteleria.Nombre_Comercial = updateHosteleria.Nombre_Comercial;
            existingHosteleria.CIF = updateHosteleria.CIF;
            existingHosteleria.Persona_Contacto = updateHosteleria.Persona_Contacto;
            existingHosteleria.Direccion = updateHosteleria.Direccion;
            existingHosteleria.Codigo_Postal = updateHosteleria.Codigo_Postal;
            existingHosteleria.Ciudad = updateHosteleria.Ciudad;
            existingHosteleria.Provincia = updateHosteleria.Provincia;
            existingHosteleria.Rol = updateHosteleria.Rol;
            existingHosteleria.Tipo_Establecimiento = updateHosteleria.Tipo_Establecimiento;
            existingHosteleria.Horario_Apertura = updateHosteleria.Horario_Apertura;
            existingHosteleria.Horario_Cierre = updateHosteleria.Horario_Cierre;
            existingHosteleria.Latitud = updateHosteleria.Latitud;
            existingHosteleria.Longitud = updateHosteleria.Longitud;

            await _hosteleriaRepository.UpdateAsync(existingHosteleria);
            
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteHosteleria(int id)
        {
            var hosteleria = await _hosteleriaRepository.GetByIdAsync(id);
            
            if (hosteleria == null)
            {
                return NotFound($"Error: No se encuentra el establecimiento con id {id}.");
            }

            await _hosteleriaRepository.DeleteAsync(id);
            
            return NoContent();
        }
    }
}