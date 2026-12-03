using Mantel0API.Enums;
using Mantel0API.Models;
using Mantel0API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mantel0API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class PedidoController : ControllerBase
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IOrganizacionRepository _organizacionRepository;

        public PedidoController(IPedidoRepository pedidoRepository, IOrganizacionRepository organizacionRepository)
        {
            this._pedidoRepository = pedidoRepository;
            this._organizacionRepository = organizacionRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PedidoDtoOut>>> GetAllPedidos()
        {
            IEnumerable<Pedido> pedidos = await _pedidoRepository.GetAllAsync();

            IEnumerable<PedidoDtoOut> pedidosDtoOuts = pedidos.Select(pedido => new PedidoDtoOut
            {
                Id_Pedido = pedido.Id_Pedido,
                UsuarioOrganizacion = new OrganizacionDtoOut
                {
                    Id_Usuario = pedido.UsuarioOrganizacion.Id_Usuario,
                    Email = pedido.UsuarioOrganizacion.Email,
                    Telefono = pedido.UsuarioOrganizacion.Telefono,
                    Nombre_Comercial = pedido.UsuarioOrganizacion.Nombre_Comercial,
                    CIF = pedido.UsuarioOrganizacion.CIF,
                    Persona_Contacto = pedido.UsuarioOrganizacion.Persona_Contacto,
                    Direccion = pedido.UsuarioOrganizacion.Direccion,
                    Codigo_Postal = pedido.UsuarioOrganizacion.Codigo_Postal,
                    Ciudad = pedido.UsuarioOrganizacion.Ciudad,
                    Provincia = pedido.UsuarioOrganizacion.Provincia,
                    RolEnum = pedido.UsuarioOrganizacion.Rol,
                    NumeroRegistroAsociaciones = pedido.UsuarioOrganizacion.NumeroRegistroAsociaciones,
                    TipoEntidadEnum = pedido.UsuarioOrganizacion.TipoEntidad,
                    NumeroBeneficiarios = pedido.UsuarioOrganizacion.NumeroBeneficiarios
                },
                Fecha_Hora = pedido.Fecha_Hora,
                EstadoPedidoEnum = pedido.Estado
            });

            return Ok(pedidosDtoOuts);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PedidoDtoOut>> GetPedido(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID debe ser mayor que cero.");
            }

            Pedido pedido = await _pedidoRepository.GetByIdAsync(id);

            if (pedido == null)
            {
                return NotFound($"Error: No se encuentra el pedido con el id {id}.");
            }

            PedidoDtoOut pedidoDtoOut = new PedidoDtoOut
            {
                Id_Pedido = pedido.Id_Pedido,
                UsuarioOrganizacion = new OrganizacionDtoOut
                {
                    Id_Usuario = pedido.UsuarioOrganizacion.Id_Usuario,
                    Email = pedido.UsuarioOrganizacion.Email,
                    Telefono = pedido.UsuarioOrganizacion.Telefono,
                    Nombre_Comercial = pedido.UsuarioOrganizacion.Nombre_Comercial,
                    CIF = pedido.UsuarioOrganizacion.CIF,
                    Persona_Contacto = pedido.UsuarioOrganizacion.Persona_Contacto,
                    Direccion = pedido.UsuarioOrganizacion.Direccion,
                    Codigo_Postal = pedido.UsuarioOrganizacion.Codigo_Postal,
                    Ciudad = pedido.UsuarioOrganizacion.Ciudad,
                    Provincia = pedido.UsuarioOrganizacion.Provincia,
                    RolEnum = pedido.UsuarioOrganizacion.Rol,
                    NumeroRegistroAsociaciones = pedido.UsuarioOrganizacion.NumeroRegistroAsociaciones,
                    TipoEntidadEnum = pedido.UsuarioOrganizacion.TipoEntidad,
                    NumeroBeneficiarios = pedido.UsuarioOrganizacion.NumeroBeneficiarios
                },
                Fecha_Hora = pedido.Fecha_Hora,
                EstadoPedidoEnum = pedido.Estado
            };

            return Ok(pedidoDtoOut);
        }

        [HttpPost]
        public async Task<ActionResult<PedidoDtoOut>> CreatePedido([FromBody] PedidoDtoIn pedidoDtoIn)
        {
            bool existeOrganizacion = await _organizacionRepository.ExisteOrganizacionAsync(pedidoDtoIn.UsuarioOrganizacion_Id);

            if (!existeOrganizacion)
            {
                return BadRequest($"Error: la organización con id {pedidoDtoIn.UsuarioOrganizacion_Id} no existe en nuestra base de datos.");
            }

            Organizacion organizacion = await _organizacionRepository.GetById(pedidoDtoIn.UsuarioOrganizacion_Id);
            Pedido pedido = new Pedido
            {
                UsuarioOrganizacion = new Organizacion
                {
                    Id_Usuario = organizacion.Id_Usuario,
                    Email = organizacion.Email,
                    Password = organizacion.Password,
                    Telefono = organizacion.Telefono,
                    Fecha_Registro = organizacion.Fecha_Registro,
                    Nombre_Comercial = organizacion.Nombre_Comercial,
                    CIF = organizacion.CIF,
                    Persona_Contacto = organizacion.Persona_Contacto,
                    Direccion = organizacion.Direccion,
                    Codigo_Postal = organizacion.Codigo_Postal,
                    Ciudad = organizacion.Ciudad,
                    Provincia = organizacion.Provincia,
                    Rol = organizacion.Rol,
                    NumeroRegistroAsociaciones = organizacion.NumeroRegistroAsociaciones,
                    TipoEntidad = organizacion.TipoEntidad,
                    NumeroBeneficiarios = organizacion.NumeroBeneficiarios
                },
                Fecha_Hora = DateTime.Now,
                Estado = EstadoPedidoEnum.Recibido
            };

            int idPedido = await _pedidoRepository.AddAsync(pedido);

            PedidoDtoOut pedidoDtoOut = new PedidoDtoOut
            {
                Id_Pedido = idPedido,
                UsuarioOrganizacion = new OrganizacionDtoOut
                {
                    Id_Usuario = pedido.UsuarioOrganizacion.Id_Usuario,
                    Email = pedido.UsuarioOrganizacion.Email,
                    Telefono = pedido.UsuarioOrganizacion.Telefono,
                    Nombre_Comercial = pedido.UsuarioOrganizacion.Nombre_Comercial,
                    CIF = pedido.UsuarioOrganizacion.CIF,
                    Persona_Contacto = pedido.UsuarioOrganizacion.Persona_Contacto,
                    Direccion = pedido.UsuarioOrganizacion.Direccion,
                    Codigo_Postal = pedido.UsuarioOrganizacion.Codigo_Postal,
                    Ciudad = pedido.UsuarioOrganizacion.Ciudad,
                    Provincia = pedido.UsuarioOrganizacion.Provincia,
                    RolEnum = pedido.UsuarioOrganizacion.Rol,
                    NumeroRegistroAsociaciones = pedido.UsuarioOrganizacion.NumeroRegistroAsociaciones,
                    TipoEntidadEnum = pedido.UsuarioOrganizacion.TipoEntidad,
                    NumeroBeneficiarios = pedido.UsuarioOrganizacion.NumeroBeneficiarios
                },
                Fecha_Hora = pedido.Fecha_Hora,
                EstadoPedidoEnum = pedido.Estado
            };

            return CreatedAtAction(nameof(GetPedido), new { id = idPedido }, pedidoDtoOut);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdatePedido(int id, [FromBody] PedidoDtoIn pedidoDtoIn)
        {
            bool existeOrganizacion = await _organizacionRepository.ExisteOrganizacionAsync(pedidoDtoIn.UsuarioOrganizacion_Id);

            if (!existeOrganizacion)
            {
                return BadRequest($"Error: la organización con id {pedidoDtoIn.UsuarioOrganizacion_Id} no existe en nuestra base de datos.");
            }

            if (id <= 0)
            {
                return BadRequest("El ID debe ser mayor que cero.");
            }

            Pedido existingPedido = await _pedidoRepository.GetByIdAsync(id);
            Organizacion existingOrganizacion = await _organizacionRepository.GetById(pedidoDtoIn.UsuarioOrganizacion_Id);

            if (existingPedido == null)
            {
                return NotFound($"Error: No se encuentra un pedido con id {id}.");
            }

            existingPedido.UsuarioOrganizacion = new Organizacion
            {
                Id_Usuario = existingOrganizacion.Id_Usuario,
                Email = existingOrganizacion.Email,
                Password = existingOrganizacion.Password,
                Telefono = existingOrganizacion.Telefono,
                Fecha_Registro = existingOrganizacion.Fecha_Registro,
                Nombre_Comercial = existingOrganizacion.Nombre_Comercial,
                CIF = existingOrganizacion.CIF,
                Persona_Contacto = existingOrganizacion.Persona_Contacto,
                Direccion = existingOrganizacion.Direccion,
                Codigo_Postal = existingOrganizacion.Codigo_Postal,
                Ciudad = existingOrganizacion.Ciudad,
                Provincia = existingOrganizacion.Provincia,
                Rol = existingOrganizacion.Rol,
                NumeroRegistroAsociaciones = existingOrganizacion.NumeroRegistroAsociaciones,
                TipoEntidad = existingOrganizacion.TipoEntidad,
                NumeroBeneficiarios = existingOrganizacion.NumeroBeneficiarios
            };
            existingPedido.Fecha_Hora = existingPedido.Fecha_Hora;
            existingPedido.Estado = existingPedido.Estado;

            await _pedidoRepository.UpdateAsync(existingPedido);

            return NoContent();
        }

    }
}