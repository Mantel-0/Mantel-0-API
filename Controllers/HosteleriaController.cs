using Mantel0API.Enums;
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
        public async Task<ActionResult<IEnumerable<HosteleriaDtoOut>>> GetAllHostelerias()
        {
            IEnumerable<Hosteleria> hosteleriaList = await _hosteleriaRepository.GetAllAsync();

            IEnumerable<HosteleriaDtoOut> hosteleriaDtoList = hosteleriaList.Select(h => new HosteleriaDtoOut
            {
                Id_Usuario = h.Id_Usuario,
                Email = h.Email,
                Telefono = h.Telefono,
                Fecha_Registro = h.Fecha_Registro,
                Nombre_Comercial = h.Nombre_Comercial,
                CIF = h.CIF,
                Persona_Contacto = h.Persona_Contacto,
                Direccion = h.Direccion,
                Codigo_Postal = h.Codigo_Postal,
                Ciudad = h.Ciudad,
                Provincia = h.Provincia,
                Rol = h.Rol,
                Tipo_Establecimiento = h.Tipo_Establecimiento,
                Horario_Apertura = h.Horario_Apertura,
                Horario_Cierre = h.Horario_Cierre,
                Latitud = h.Latitud,
                Longitud = h.Longitud
            }).ToList();

            return Ok(hosteleriaDtoList);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<HosteleriaDtoOut>> GetByIdHosteleria(int id)
        {
            Hosteleria hosteleria = await _hosteleriaRepository.GetByIdAsync(id);

            if (hosteleria == null)
            {
                return NotFound($"Error: No se encuentra el establecimiento con id {id}");
            }

            HosteleriaDtoOut hosteleriaDto = new HosteleriaDtoOut
            {
                Id_Usuario = hosteleria.Id_Usuario,
                Email = hosteleria.Email,
                Telefono = hosteleria.Telefono,
                Fecha_Registro = hosteleria.Fecha_Registro,
                Nombre_Comercial = hosteleria.Nombre_Comercial,
                CIF = hosteleria.CIF,
                Persona_Contacto = hosteleria.Persona_Contacto,
                Direccion = hosteleria.Direccion,
                Codigo_Postal = hosteleria.Codigo_Postal,
                Ciudad = hosteleria.Ciudad,
                Provincia = hosteleria.Provincia,
                Rol = hosteleria.Rol,
                Tipo_Establecimiento = hosteleria.Tipo_Establecimiento,
                Horario_Apertura = hosteleria.Horario_Apertura,
                Horario_Cierre = hosteleria.Horario_Cierre,
                Latitud = hosteleria.Latitud,
                Longitud = hosteleria.Longitud
            };

            return Ok(hosteleriaDto);
        }

        [HttpPost]
        public async Task<ActionResult<HosteleriaDtoOut>> CreateHosteleria(HosteleriaDtoIn hosteleriaDtoIn)
        {
            Hosteleria hosteleria = new Hosteleria
            {
                Email = hosteleriaDtoIn.Email,
                Password = hosteleriaDtoIn.Password,
                Telefono = hosteleriaDtoIn.Telefono,
                Nombre_Comercial = hosteleriaDtoIn.Nombre_Comercial,
                CIF = hosteleriaDtoIn.CIF,
                Persona_Contacto = hosteleriaDtoIn.Persona_Contacto,
                Direccion = hosteleriaDtoIn.Direccion,
                Codigo_Postal = hosteleriaDtoIn.Codigo_Postal,
                Ciudad = hosteleriaDtoIn.Ciudad,
                Provincia = hosteleriaDtoIn.Provincia,
                Rol = RolEnum.Hosteleria,
                Tipo_Establecimiento = hosteleriaDtoIn.Tipo_Establecimiento,
                Horario_Apertura = hosteleriaDtoIn.Horario_Apertura,
                Horario_Cierre = hosteleriaDtoIn.Horario_Cierre,
                Latitud = hosteleriaDtoIn.Latitud,
                Longitud = hosteleriaDtoIn.Longitud
            };

            int idHosteleria = await _hosteleriaRepository.AddAsync(hosteleria);

            HosteleriaDtoOut hosteleriaDtoOut = new HosteleriaDtoOut
            {
                Id_Usuario = idHosteleria,
                Email = hosteleria.Email,
                Telefono = hosteleria.Telefono,
                Fecha_Registro = hosteleria.Fecha_Registro,
                Nombre_Comercial = hosteleria.Nombre_Comercial,
                CIF = hosteleria.CIF,
                Persona_Contacto = hosteleria.Persona_Contacto,
                Direccion = hosteleria.Direccion,
                Codigo_Postal = hosteleria.Codigo_Postal,
                Ciudad = hosteleria.Ciudad,
                Provincia = hosteleria.Provincia,
                Rol = hosteleria.Rol,
                Tipo_Establecimiento = hosteleria.Tipo_Establecimiento,
                Horario_Apertura = hosteleria.Horario_Apertura,
                Horario_Cierre = hosteleria.Horario_Cierre,
                Latitud = hosteleria.Latitud,
                Longitud = hosteleria.Longitud
            };

            return CreatedAtAction(nameof(GetByIdHosteleria), new { id = idHosteleria }, hosteleriaDtoOut);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateHosteleria(int id, HosteleriaDtoIn updateHosteleriaDtoIn)
        {
            var existingHosteleria = await _hosteleriaRepository.GetByIdAsync(id);

            if (existingHosteleria == null)
            {
                return NotFound($"Error: No se encuentra el establecimiento con id {id}.");
            }

            existingHosteleria.Email = updateHosteleriaDtoIn.Email;
            existingHosteleria.Password = updateHosteleriaDtoIn.Password;
            existingHosteleria.Telefono = updateHosteleriaDtoIn.Telefono;
            existingHosteleria.Nombre_Comercial = updateHosteleriaDtoIn.Nombre_Comercial;
            existingHosteleria.CIF = updateHosteleriaDtoIn.CIF;
            existingHosteleria.Persona_Contacto = updateHosteleriaDtoIn.Persona_Contacto;
            existingHosteleria.Direccion = updateHosteleriaDtoIn.Direccion;
            existingHosteleria.Codigo_Postal = updateHosteleriaDtoIn.Codigo_Postal;
            existingHosteleria.Ciudad = updateHosteleriaDtoIn.Ciudad;
            existingHosteleria.Provincia = updateHosteleriaDtoIn.Provincia;
            existingHosteleria.Tipo_Establecimiento = updateHosteleriaDtoIn.Tipo_Establecimiento;
            existingHosteleria.Horario_Apertura = updateHosteleriaDtoIn.Horario_Apertura;
            existingHosteleria.Horario_Cierre = updateHosteleriaDtoIn.Horario_Cierre;
            existingHosteleria.Latitud = updateHosteleriaDtoIn.Latitud;
            existingHosteleria.Longitud = updateHosteleriaDtoIn.Longitud;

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

        [HttpGet("estadisticas")]
        public async Task<ActionResult<IEnumerable<HosteleriaEstadisticasDtoOut>>> GetEstadisticas()
        {
            IEnumerable<HosteleriaEstadisticasDtoOut> estadisticas = await _hosteleriaRepository.GetEstadisticasAsync();
            return Ok(estadisticas);
        }
        
        [HttpGet("filtrar")]
        public async Task<ActionResult<IEnumerable<HosteleriaDtoOut>>> FiltrarHostelerias([FromQuery] string? ciudad, [FromQuery] TipoEstablecimientoEnum? tipoEstablecimientoEnum)
        {
            IEnumerable<Hosteleria> hostelerias = await _hosteleriaRepository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(ciudad))
            {
                hostelerias = hostelerias.Where(hosteleria => hosteleria.Ciudad != null && hosteleria.Ciudad.Equals(ciudad, StringComparison.OrdinalIgnoreCase));
            }
            
            if (tipoEstablecimientoEnum.HasValue)
            {
                hostelerias = hostelerias.Where(hosteleria => hosteleria.Tipo_Establecimiento == tipoEstablecimientoEnum.Value - 1);
            }

            IEnumerable<HosteleriaDtoOut> resultado = hostelerias.Select(hosteleria => new HosteleriaDtoOut
            {
                Id_Usuario = hosteleria.Id_Usuario,
                Email = hosteleria.Email,
                Telefono = hosteleria.Telefono,
                Fecha_Registro = hosteleria.Fecha_Registro,
                Nombre_Comercial = hosteleria.Nombre_Comercial,
                CIF = hosteleria.CIF,
                Persona_Contacto = hosteleria.Persona_Contacto,
                Direccion = hosteleria.Direccion,
                Codigo_Postal = hosteleria.Codigo_Postal,
                Ciudad = hosteleria.Ciudad,
                Provincia = hosteleria.Provincia,
                Rol = hosteleria.Rol,
                Tipo_Establecimiento = hosteleria.Tipo_Establecimiento,
                Horario_Apertura = hosteleria.Horario_Apertura,
                Horario_Cierre = hosteleria.Horario_Cierre,
                Latitud = hosteleria.Latitud,
                Longitud = hosteleria.Longitud
            }).ToList();

            return Ok(resultado);
        }
    }
}