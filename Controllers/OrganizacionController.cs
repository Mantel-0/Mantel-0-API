using Mantel0API.Enums;
using Mantel0API.Models;
using Mantel0API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mantel0API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class OrganizacionController : ControllerBase
    {
        private readonly IOrganizacionRepository _respository;

        public OrganizacionController(IOrganizacionRepository organizacionRepository)
        {
            _respository = organizacionRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrganizacionDtoOut>>> GetAllOrganizaciones()
        {
            IEnumerable<Organizacion> organizaciones = await _respository.GetAll();

            IEnumerable<OrganizacionDtoOut> organizacionDtoOut = organizaciones.Select(organizacion => new OrganizacionDtoOut
            {
                Id_Usuario = organizacion.Id_Usuario,
                Email = organizacion.Email,
                Telefono = organizacion.Telefono,
                Nombre_Comercial = organizacion.Nombre_Comercial,
                CIF = organizacion.CIF,
                Persona_Contacto = organizacion.Persona_Contacto,
                Direccion = organizacion.Direccion,
                Codigo_Postal = organizacion.Codigo_Postal,
                Ciudad = organizacion.Ciudad,
                Provincia = organizacion.Provincia,
                RolEnum = organizacion.Rol,
                NumeroRegistroAsociaciones = organizacion.NumeroRegistroAsociaciones,
                TipoEntidadEnum = organizacion.TipoEntidad,
                NumeroBeneficiarios = organizacion.NumeroBeneficiarios,
            });

            return Ok(organizacionDtoOut);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrganizacionDtoOut>> GetByIdOrganizacion(int id)
        {
            Organizacion organizacion = await _respository.GetById(id);

            if (organizacion == null)
            {
                return NotFound($"Error: No se encuentra la Organización con id {id}");
            }

            OrganizacionDtoOut organizacionDtoOut = new OrganizacionDtoOut
            {
                Id_Usuario = organizacion.Id_Usuario,
                Email = organizacion.Email,
                Telefono = organizacion.Telefono,
                Nombre_Comercial = organizacion.Nombre_Comercial,
                CIF = organizacion.CIF,
                Persona_Contacto = organizacion.Persona_Contacto,
                Direccion = organizacion.Direccion,
                Codigo_Postal = organizacion.Codigo_Postal,
                Ciudad = organizacion.Ciudad,
                Provincia = organizacion.Provincia,
                RolEnum = organizacion.Rol,
                NumeroRegistroAsociaciones = organizacion.NumeroRegistroAsociaciones,
                TipoEntidadEnum = organizacion.TipoEntidad,
                NumeroBeneficiarios = organizacion.NumeroBeneficiarios,
            };

            return Ok(organizacionDtoOut);
        }

        [HttpPost]
        public async Task<ActionResult<OrganizacionDtoOut>> CreateOrganizacion(OrganizacionDtoIn organizacionDtoIn)
        {
            Organizacion organizacion = new Organizacion
            {
                Email = organizacionDtoIn.Email,
                Password = organizacionDtoIn.Password,
                Telefono = organizacionDtoIn.Telefono,
                Nombre_Comercial = organizacionDtoIn.Nombre_Comercial,
                CIF = organizacionDtoIn.CIF,
                Persona_Contacto = organizacionDtoIn.Persona_Contacto,
                Direccion = organizacionDtoIn.Direccion,
                Codigo_Postal = organizacionDtoIn.Codigo_Postal,
                Ciudad = organizacionDtoIn.Ciudad,
                Provincia = organizacionDtoIn.Provincia,
                Rol = RolEnum.Organizacion,
                NumeroRegistroAsociaciones = organizacionDtoIn.NumeroRegistroAsociaciones,
                TipoEntidad = organizacionDtoIn.TipoEntidad,
                NumeroBeneficiarios = organizacionDtoIn.NumeroBeneficiarios
            };

            int idOrganizacion = await _respository.Add(organizacion);

            OrganizacionDtoOut organizacionDtoOut = new OrganizacionDtoOut
            {
                Id_Usuario = idOrganizacion,
                Email = organizacion.Email,
                Telefono = organizacion.Telefono,
                Nombre_Comercial = organizacion.Nombre_Comercial,
                CIF = organizacion.CIF,
                Persona_Contacto = organizacion.Persona_Contacto,
                Direccion = organizacion.Direccion,
                Codigo_Postal = organizacion.Codigo_Postal,
                Ciudad = organizacion.Ciudad,
                Provincia = organizacion.Provincia,
                RolEnum = organizacion.Rol,
                NumeroRegistroAsociaciones = organizacion.NumeroRegistroAsociaciones,
                TipoEntidadEnum = organizacion.TipoEntidad,
                NumeroBeneficiarios = organizacion.NumeroBeneficiarios
            };

            return CreatedAtAction(nameof(GetByIdOrganizacion), new { id = idOrganizacion }, organizacionDtoOut);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateOrganizacion(int id, OrganizacionDtoIn updateOrganizacionDtoIn)
        {
            Organizacion existingOrganizacion = await _respository.GetById(id);

            if (existingOrganizacion == null)
            {
                return NotFound($"Error: No se encuentra la Organización con id {id}.");
            }

            existingOrganizacion.Email = updateOrganizacionDtoIn.Email;
            existingOrganizacion.Telefono = updateOrganizacionDtoIn.Telefono;
            existingOrganizacion.Password = updateOrganizacionDtoIn.Password;
            existingOrganizacion.Nombre_Comercial = updateOrganizacionDtoIn.Nombre_Comercial;
            existingOrganizacion.CIF = updateOrganizacionDtoIn.CIF;
            existingOrganizacion.Persona_Contacto = updateOrganizacionDtoIn.Persona_Contacto;
            existingOrganizacion.Direccion = updateOrganizacionDtoIn.Direccion;
            existingOrganizacion.Codigo_Postal = updateOrganizacionDtoIn.Codigo_Postal;
            existingOrganizacion.Ciudad = updateOrganizacionDtoIn.Ciudad;
            existingOrganizacion.Provincia = updateOrganizacionDtoIn.Provincia;
            existingOrganizacion.NumeroRegistroAsociaciones = updateOrganizacionDtoIn.NumeroRegistroAsociaciones;
            existingOrganizacion.TipoEntidad = updateOrganizacionDtoIn.TipoEntidad;
            existingOrganizacion.NumeroBeneficiarios = updateOrganizacionDtoIn.NumeroBeneficiarios;

            await _respository.Update(existingOrganizacion);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteOrganizacion(int id)
        {
            Organizacion organizacion = await _respository.GetById(id);

            if(organizacion == null)
            {
                return NotFound($"Error: No se encuentra la Organización con id {id}.");
            }

            await _respository.Delete(id);

            return NoContent();
        }

        [HttpGet("estadisticas")]
        public async Task<ActionResult<IEnumerable<OrganizacionEstadisticasDtoOut>>> GetEstadisticas()
        {
            IEnumerable<OrganizacionEstadisticasDtoOut> listaEstadisticas = await _respository.GetEstadisticasAsync();

            return Ok(listaEstadisticas);
        }
    }
}
