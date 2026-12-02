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

    }
}