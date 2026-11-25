using Mantel0API.Enums;
using Mantel0API.Models;
using Mantel0API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mantel0API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class OrganizacionController: ControllerBase
    {
        private readonly IOrganizacionRepository  _respository;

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
                Rol = organizacion.Rol,
                NumeroRegistroAsociaciones = organizacion.NumeroRegistroAsociaciones,
                TipoEntidad = organizacion.TipoEntidad,
                NumeroBeneficiarios = organizacion.NumeroBeneficiarios,
            });

            return Ok(organizacionDtoOut);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrganizacionDtoOut>> GetOrganizacion(int id)
        {
            Organizacion organizacion = await _respository.GetById(id);

            if(organizacion == null)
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
                Rol = organizacion.Rol,
                NumeroRegistroAsociaciones = organizacion.NumeroRegistroAsociaciones,
                TipoEntidad = organizacion.TipoEntidad,
                NumeroBeneficiarios = organizacion.NumeroBeneficiarios,
            };

            return Ok(organizacionDtoOut);
        }
    }
}
