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
        private readonly IPlatoRepository _platoRepository;

        public PedidoController(IPedidoRepository pedidoRepository, IOrganizacionRepository organizacionRepository, IPlatoRepository platoRepository)
        {
            this._pedidoRepository = pedidoRepository;
            this._organizacionRepository = organizacionRepository;
            this._platoRepository = platoRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PedidoDtoOut>>> GetAllPedidos()
        {
            IEnumerable<Pedido> pedidos = await _pedidoRepository.GetAllAsync();
            List<PedidoDtoOut> pedidosDtoOuts = new List<PedidoDtoOut>();

            foreach (Pedido pedido in pedidos)
            {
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
                    EstadoPedidoEnum = pedido.Estado,
                    ListaPedidosPlatos = new List<LineaPedidoPlatoDtoOut>()
                };

                foreach (LineaPedidoPlato linea in pedido.ListaPedidosPlatos)
                {
                    Plato plato = await _platoRepository.GetByIdAsync(linea.Plato_Id);

                    if (plato != null)
                    {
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
                            EstadoEnum = plato.Estado,

                            Ingredientes = plato.Ingredientes.Select(ingrediente => new IngredienteDtoOut
                            {
                                Id = ingrediente.Id,
                                Nombre = ingrediente.Nombre,
                                Descripcion = ingrediente.Descripcion,
                                Imagen = ingrediente.Imagen,

                                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                                {
                                    Id = alergeno.Id,
                                    Nombre = alergeno.Nombre,
                                    Descripcion = alergeno.Descripcion
                                }).ToList()

                            }).ToList()
                        };

                        LineaPedidoPlatoDtoOut lineaDtoOut = new LineaPedidoPlatoDtoOut
                        {
                            Cantidad = linea.Cantidad,

                            ListadoPlatos = new List<PlatoDtoOut>
                            {
                                platoDtoOut
                            }
                        };

                        pedidoDtoOut.ListaPedidosPlatos.Add(lineaDtoOut);
                    }
                }

                pedidosDtoOuts.Add(pedidoDtoOut);
            }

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
        public async Task<ActionResult<PedidoDtoOut>> CreatePedido([FromBody] PedidoPostDtoIn pedidoDtoIn)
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
        public async Task<ActionResult> UpdatePedido(int id, [FromBody] PedidoPutDtoIn pedidoDtoIn)
        {

            if (id <= 0)
            {
                return BadRequest("El ID debe ser mayor que cero.");
            }

            Pedido existingPedido = await _pedidoRepository.GetByIdAsync(id);

            if (existingPedido == null)
            {
                return NotFound($"Error: No se encuentra un pedido con id {id}.");
            }

            await _pedidoRepository.UpdateAsync(existingPedido);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeletePedido(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID debe ser mayor que cero.");
            }

            Pedido pedido = await _pedidoRepository.GetByIdAsync(id);

            if (pedido == null)
            {
                return NotFound($"Error: No se encuentra un pedido con id {id}.");
            }

            await _pedidoRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}