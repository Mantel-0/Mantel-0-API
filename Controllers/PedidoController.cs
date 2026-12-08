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
        private readonly ILoteDespensaRepository _loteRepository;
        private readonly IHosteleriaRepository _hosteleriaRepository;

        public PedidoController(IPedidoRepository pedidoRepository, IOrganizacionRepository organizacionRepository, IPlatoRepository platoRepository, ILoteDespensaRepository loteDespensaRepository, IHosteleriaRepository hosteleriaRepository)
        {
            this._pedidoRepository = pedidoRepository;
            this._organizacionRepository = organizacionRepository;
            this._platoRepository = platoRepository;
            this._loteRepository = loteDespensaRepository;
            this._hosteleriaRepository = hosteleriaRepository;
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
                    ListaPedidosPlatos = new List<LineaPedidoPlatoDtoOut>(),
                    ListaPedidosLotes = new List<LineaPedidoLoteDtoOut>()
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
                                IdIngrediente = ingrediente.Id,
                                Nombre = ingrediente.Nombre,
                                Descripcion = ingrediente.Descripcion,
                                Imagen = ingrediente.Imagen,

                                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                                {
                                    IdAlergeno = alergeno.Id,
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

                foreach (LineaPedidoLote linea in pedido.ListaPedidosLoteDespensa)
                {
                    LoteDespensa loteDespensa = await _loteRepository.GetById(linea.LoteDespensa_Id);

                    if (loteDespensa != null)
                    {
                        LoteDespensaDtoOut loteDespensaDtoOut = new LoteDespensaDtoOut
                        {
                            Id_LoteDespensa = loteDespensa.Id_LoteDespensa,
                            UsuarioHosteleria = new HosteleriaDtoOut
                            {
                                Id_Usuario = loteDespensa.Hosteleria_Id,
                                Email = loteDespensa.UsuarioHosteleria.Email,
                                Telefono = loteDespensa.UsuarioHosteleria.Telefono,
                                Fecha_Registro = loteDespensa.UsuarioHosteleria.Fecha_Registro,
                                Nombre_Comercial = loteDespensa.UsuarioHosteleria.Nombre_Comercial,
                                CIF = loteDespensa.UsuarioHosteleria.CIF,
                                Persona_Contacto = loteDespensa.UsuarioHosteleria.Persona_Contacto,
                                Direccion = loteDespensa.UsuarioHosteleria.Direccion,
                                Codigo_Postal = loteDespensa.UsuarioHosteleria.Codigo_Postal,
                                Ciudad = loteDespensa.UsuarioHosteleria.Ciudad,
                                Provincia = loteDespensa.UsuarioHosteleria.Provincia,
                                Rol = loteDespensa.UsuarioHosteleria.Rol,
                                Tipo_Establecimiento = loteDespensa.UsuarioHosteleria.Tipo_Establecimiento,
                                Horario_Apertura = loteDespensa.UsuarioHosteleria.Horario_Apertura,
                                Horario_Cierre = loteDespensa.UsuarioHosteleria.Horario_Cierre,
                                Latitud = loteDespensa.UsuarioHosteleria.Latitud,
                                Longitud = loteDespensa.UsuarioHosteleria.Longitud
                            },

                            Ingrediente = new IngredienteDtoOut
                            {
                                IdIngrediente = loteDespensa.Ingrediente_Id,
                                Nombre = loteDespensa.Ingrediente.Nombre,
                                Descripcion = loteDespensa.Ingrediente.Descripcion,
                                Imagen = loteDespensa.Ingrediente.Imagen,

                                Alergenos = loteDespensa.Ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                                {
                                    IdAlergeno = alergeno.Id,
                                    Nombre = alergeno.Nombre,
                                    Descripcion = alergeno.Descripcion
                                }).ToList()
                            },

                            Nombre = loteDespensa.Nombre,
                            Cantidad_Inicial = loteDespensa.Cantidad_Inicial,
                            Cantidad_Stock = loteDespensa.Cantidad_Stock,
                            Fecha_Limite = loteDespensa.Fecha_Limite,
                            EnumEstado = loteDespensa.Estado
                        };

                        LineaPedidoLoteDtoOut lineaDtoOut = new LineaPedidoLoteDtoOut
                        {
                            Cantidad = linea.Cantidad,

                            ListadoLotesDespensa = new List<LoteDespensaDtoOut>
                            {
                                loteDespensaDtoOut
                            }
                        };

                        pedidoDtoOut.ListaPedidosLotes.Add(lineaDtoOut);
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
                EstadoPedidoEnum = pedido.Estado,
                ListaPedidosPlatos = new List<LineaPedidoPlatoDtoOut>(),
                ListaPedidosLotes = new List<LineaPedidoLoteDtoOut>()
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
                            IdIngrediente = ingrediente.Id,
                            Nombre = ingrediente.Nombre,
                            Descripcion = ingrediente.Descripcion,
                            Imagen = ingrediente.Imagen,

                            Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                            {
                                IdAlergeno = alergeno.Id,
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

            foreach (LineaPedidoLote linea in pedido.ListaPedidosLoteDespensa)
            {
                LoteDespensa loteDespensa = await _loteRepository.GetById(linea.LoteDespensa_Id);

                if (loteDespensa != null)
                {
                    LoteDespensaDtoOut loteDespensaDtoOut = new LoteDespensaDtoOut
                    {
                        Id_LoteDespensa = loteDespensa.Id_LoteDespensa,
                        UsuarioHosteleria = new HosteleriaDtoOut
                        {
                            Id_Usuario = loteDespensa.Hosteleria_Id,
                            Email = loteDespensa.UsuarioHosteleria.Email,
                            Telefono = loteDespensa.UsuarioHosteleria.Telefono,
                            Fecha_Registro = loteDespensa.UsuarioHosteleria.Fecha_Registro,
                            Nombre_Comercial = loteDespensa.UsuarioHosteleria.Nombre_Comercial,
                            CIF = loteDespensa.UsuarioHosteleria.CIF,
                            Persona_Contacto = loteDespensa.UsuarioHosteleria.Persona_Contacto,
                            Direccion = loteDespensa.UsuarioHosteleria.Direccion,
                            Codigo_Postal = loteDespensa.UsuarioHosteleria.Codigo_Postal,
                            Ciudad = loteDespensa.UsuarioHosteleria.Ciudad,
                            Provincia = loteDespensa.UsuarioHosteleria.Provincia,
                            Rol = loteDespensa.UsuarioHosteleria.Rol,
                            Tipo_Establecimiento = loteDespensa.UsuarioHosteleria.Tipo_Establecimiento,
                            Horario_Apertura = loteDespensa.UsuarioHosteleria.Horario_Apertura,
                            Horario_Cierre = loteDespensa.UsuarioHosteleria.Horario_Cierre,
                            Latitud = loteDespensa.UsuarioHosteleria.Latitud,
                            Longitud = loteDespensa.UsuarioHosteleria.Longitud
                        },

                        Ingrediente = new IngredienteDtoOut
                        {
                            IdIngrediente = loteDespensa.Ingrediente_Id,
                            Nombre = loteDespensa.Ingrediente.Nombre,
                            Descripcion = loteDespensa.Ingrediente.Descripcion,
                            Imagen = loteDespensa.Ingrediente.Imagen,

                            Alergenos = loteDespensa.Ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                            {
                                IdAlergeno = alergeno.Id,
                                Nombre = alergeno.Nombre,
                                Descripcion = alergeno.Descripcion
                            }).ToList()
                        },

                        Nombre = loteDespensa.Nombre,
                        Cantidad_Inicial = loteDespensa.Cantidad_Inicial,
                        Cantidad_Stock = loteDespensa.Cantidad_Stock,
                        Fecha_Limite = loteDespensa.Fecha_Limite,
                        EnumEstado = loteDespensa.Estado
                    };

                    LineaPedidoLoteDtoOut lineaDtoOut = new LineaPedidoLoteDtoOut
                    {
                        Cantidad = linea.Cantidad,

                        ListadoLotesDespensa = new List<LoteDespensaDtoOut>
                            {
                                loteDespensaDtoOut
                            }
                    };

                    pedidoDtoOut.ListaPedidosLotes.Add(lineaDtoOut);
                }
            }

            return Ok(pedidoDtoOut);
        }

        [HttpPost]
        public async Task<ActionResult<PedidoDtoOut>> CreatePedido([FromBody] PedidoPostDtoIn pedidoDtoIn)
        {
            if (pedidoDtoIn == null)
            {
                return BadRequest("Los datos del pedido son obligatorios.");
            }

            if (pedidoDtoIn.UsuarioOrganizacion_Id <= 0)
            {
                return BadRequest("El ID de la organización debe ser mayor que cero.");
            }

            if ((pedidoDtoIn.Lista_PedidoPlato == null || !pedidoDtoIn.Lista_PedidoPlato.Any()) && (pedidoDtoIn.Lista_PedidoLote == null || !pedidoDtoIn.Lista_PedidoLote.Any()))
            {
                return BadRequest("El pedido debe contener al menos un plato o un lote de ingrediente.");
            }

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
                Estado = EstadoPedidoEnum.Recibido,
                ListaPedidosPlatos = new List<LineaPedidoPlato>(),
                ListaPedidosLoteDespensa = new List<LineaPedidoLote>()
            };

            if (pedidoDtoIn.Lista_PedidoPlato != null)
            {

                foreach (LineaPedidoPlatoDtoIn lineaDtoIn in pedidoDtoIn.Lista_PedidoPlato)
                {
                    if (lineaDtoIn.Plato_Id <= 0 || lineaDtoIn.Cantidad <= 0)
                    {
                        return BadRequest("El ID del plato y la cantidad deben ser mayores que cero.");
                    }

                    Plato plato = await _platoRepository.GetByIdAsync(lineaDtoIn.Plato_Id);

                    if (plato == null)
                    {
                        return BadRequest($"El plato con id {lineaDtoIn.Plato_Id} no existe.");
                    }

                    if (plato.Cantidad_Stock < lineaDtoIn.Cantidad)
                    {
                        return BadRequest($"Error: No hay suficiente stock del plato {plato.Nombre}. Stock disponible: {plato.Cantidad_Stock} unidades.");
                    }

                    LineaPedidoPlato linea = new LineaPedidoPlato
                    {
                        Plato_Id = lineaDtoIn.Plato_Id,
                        Cantidad = lineaDtoIn.Cantidad
                    };

                    pedido.ListaPedidosPlatos.Add(linea);
                }
            }

            if (pedidoDtoIn.Lista_PedidoLote != null)
            {
                foreach (LineaPedidoLoteDtoIn lineaDtoIn in pedidoDtoIn.Lista_PedidoLote)
                {
                    if (lineaDtoIn.LoteDespensa_Id <= 0 || lineaDtoIn.Cantidad <= 0)
                    {
                        return BadRequest("El ID del lote y la cantidad deben ser mayores que cero.");
                    }

                    LoteDespensa loteDespensa = await _loteRepository.GetById(lineaDtoIn.LoteDespensa_Id);

                    if (loteDespensa == null)
                    {
                        return BadRequest($"El lote con id {lineaDtoIn.LoteDespensa_Id} no existe.");
                    }

                    if (loteDespensa.Cantidad_Stock < lineaDtoIn.Cantidad)
                    {
                        return BadRequest($"Error: No hay suficiente stock del lote {loteDespensa.Nombre}. Stock disponible: {loteDespensa.Cantidad_Stock} unidades.");
                    }

                    LineaPedidoLote linea = new LineaPedidoLote
                    {
                        LoteDespensa_Id = lineaDtoIn.LoteDespensa_Id,
                        Cantidad = lineaDtoIn.Cantidad
                    };

                    pedido.ListaPedidosLoteDespensa.Add(linea);
                }
            }

            int newIdPedido = await _pedidoRepository.AddAsync(pedido);

            PedidoDtoOut pedidoDtoOut = new PedidoDtoOut
            {
                Id_Pedido = newIdPedido,

                UsuarioOrganizacion = new OrganizacionDtoOut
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
                    NumeroBeneficiarios = organizacion.NumeroBeneficiarios
                },

                Fecha_Hora = pedido.Fecha_Hora,
                EstadoPedidoEnum = pedido.Estado,
                ListaPedidosPlatos = new List<LineaPedidoPlatoDtoOut>(),
                ListaPedidosLotes = new List<LineaPedidoLoteDtoOut>()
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
                            IdIngrediente = ingrediente.Id,
                            Nombre = ingrediente.Nombre,
                            Descripcion = ingrediente.Descripcion,
                            Imagen = ingrediente.Imagen,

                            Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                            {
                                IdAlergeno = alergeno.Id,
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

            foreach (LineaPedidoLote linea in pedido.ListaPedidosLoteDespensa)
            {
                LoteDespensa loteDespensa = await _loteRepository.GetById(linea.LoteDespensa_Id);

                if (loteDespensa != null)
                {
                    LoteDespensaDtoOut loteDespensaDtoOut = new LoteDespensaDtoOut
                    {
                        Id_LoteDespensa = loteDespensa.Id_LoteDespensa,
                        UsuarioHosteleria = new HosteleriaDtoOut
                        {
                            Id_Usuario = loteDespensa.Hosteleria_Id,
                            Email = loteDespensa.UsuarioHosteleria.Email,
                            Telefono = loteDespensa.UsuarioHosteleria.Telefono,
                            Fecha_Registro = loteDespensa.UsuarioHosteleria.Fecha_Registro,
                            Nombre_Comercial = loteDespensa.UsuarioHosteleria.Nombre_Comercial,
                            CIF = loteDespensa.UsuarioHosteleria.CIF,
                            Persona_Contacto = loteDespensa.UsuarioHosteleria.Persona_Contacto,
                            Direccion = loteDespensa.UsuarioHosteleria.Direccion,
                            Codigo_Postal = loteDespensa.UsuarioHosteleria.Codigo_Postal,
                            Ciudad = loteDespensa.UsuarioHosteleria.Ciudad,
                            Provincia = loteDespensa.UsuarioHosteleria.Provincia,
                            Rol = loteDespensa.UsuarioHosteleria.Rol,
                            Tipo_Establecimiento = loteDespensa.UsuarioHosteleria.Tipo_Establecimiento,
                            Horario_Apertura = loteDespensa.UsuarioHosteleria.Horario_Apertura,
                            Horario_Cierre = loteDespensa.UsuarioHosteleria.Horario_Cierre,
                            Latitud = loteDespensa.UsuarioHosteleria.Latitud,
                            Longitud = loteDespensa.UsuarioHosteleria.Longitud
                        },

                        Ingrediente = new IngredienteDtoOut
                        {
                            IdIngrediente = loteDespensa.Ingrediente_Id,
                            Nombre = loteDespensa.Ingrediente.Nombre,
                            Descripcion = loteDespensa.Ingrediente.Descripcion,
                            Imagen = loteDespensa.Ingrediente.Imagen,

                            Alergenos = loteDespensa.Ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                            {
                                IdAlergeno = alergeno.Id,
                                Nombre = alergeno.Nombre,
                                Descripcion = alergeno.Descripcion
                            }).ToList()
                        },

                        Nombre = loteDespensa.Nombre,
                        Cantidad_Inicial = loteDespensa.Cantidad_Inicial,
                        Cantidad_Stock = loteDespensa.Cantidad_Stock,
                        Fecha_Limite = loteDespensa.Fecha_Limite,
                        EnumEstado = loteDespensa.Estado
                    };

                    LineaPedidoLoteDtoOut lineaDtoOut = new LineaPedidoLoteDtoOut
                    {
                        Cantidad = linea.Cantidad,

                        ListadoLotesDespensa = new List<LoteDespensaDtoOut>
                            {
                                loteDespensaDtoOut
                            }
                    };

                    pedidoDtoOut.ListaPedidosLotes.Add(lineaDtoOut);
                }
            }

            return CreatedAtAction(nameof(GetPedido), new { id = newIdPedido }, pedidoDtoOut);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdatePedido(int id, [FromBody] PedidoPutDtoIn pedidoDtoIn)
        {

            if (id <= 0)
            {
                return BadRequest("El ID debe ser mayor que cero.");
            }

            if (pedidoDtoIn == null)
            {
                return BadRequest("Los datos del pedido son obligatorios.");
            }

            if ((pedidoDtoIn.Lista_PedidoPlato == null || !pedidoDtoIn.Lista_PedidoPlato.Any()) && (pedidoDtoIn.Lista_PedidoLote == null || !pedidoDtoIn.Lista_PedidoLote.Any()))
            {
                return BadRequest("El pedido debe contener al menos un plato o un lote de ingrediente.");
            }

            Pedido existingPedido = await _pedidoRepository.GetByIdAsync(id);

            if (existingPedido == null)
            {
                return NotFound($"Error: No se encuentra un pedido con id {id}.");
            }

            List<LineaPedidoPlato> nuevasLineasPlatos = new List<LineaPedidoPlato>();
            List<LineaPedidoLote> nuevasLineasLotes = new List<LineaPedidoLote>();

            if (pedidoDtoIn.Lista_PedidoPlato != null)
            {
                foreach (LineaPedidoPlatoDtoIn lineaDtoIn in pedidoDtoIn.Lista_PedidoPlato)
                {
                    if (lineaDtoIn.Plato_Id <= 0 || lineaDtoIn.Cantidad <= 0)
                    {
                        return BadRequest("El ID del plato y la cantidad deben ser mayores que cero.");
                    }

                    Plato plato = await _platoRepository.GetByIdAsync(lineaDtoIn.Plato_Id);

                    if (plato == null)
                    {
                        return BadRequest($"El plato con id {lineaDtoIn.Plato_Id} no existe.");
                    }

                    int cantidadAnterior = existingPedido.ListaPedidosPlatos?.FirstOrDefault(plato => plato.Plato_Id == lineaDtoIn.Plato_Id)?.Cantidad ?? 0;
                    int stockDisponibleReal = plato.Cantidad_Stock + cantidadAnterior;

                    if (stockDisponibleReal < lineaDtoIn.Cantidad)
                    {
                        return BadRequest($"Error: No hay suficiente stock del plato {plato.Nombre}. Stock disponible: {stockDisponibleReal} unidades.");
                    }

                    nuevasLineasPlatos.Add(new LineaPedidoPlato
                    {
                        Pedido_Id = id,
                        Plato_Id = lineaDtoIn.Plato_Id,
                        Cantidad = lineaDtoIn.Cantidad
                    });
                }
            }

            if (pedidoDtoIn.Lista_PedidoLote != null)
            {
                foreach (LineaPedidoLoteDtoIn lineaDtoIn in pedidoDtoIn.Lista_PedidoLote)
                {
                    if (lineaDtoIn.LoteDespensa_Id <= 0 || lineaDtoIn.Cantidad <= 0)
                    {
                        return BadRequest("El ID del lote y la cantidad deben ser mayores que cero.");
                    }

                    LoteDespensa lote = await _loteRepository.GetById(lineaDtoIn.LoteDespensa_Id);

                    if (lote == null)
                    {
                        return BadRequest($"El lote con id {lineaDtoIn.LoteDespensa_Id} no existe.");
                    }

                    int cantidadAnterior = existingPedido.ListaPedidosLoteDespensa?.FirstOrDefault(lote => lote.LoteDespensa_Id == lineaDtoIn.LoteDespensa_Id)?.Cantidad ?? 0;
                    int stockDisponibleReal = lote.Cantidad_Stock + cantidadAnterior;

                    if (stockDisponibleReal < lineaDtoIn.Cantidad)
                    {
                        return BadRequest($"Error: No hay suficiente stock del lote {lote.Nombre}. Stock disponible: {stockDisponibleReal} unidades.");
                    }

                    nuevasLineasLotes.Add(new LineaPedidoLote
                    {
                        Pedido_Id = id,
                        LoteDespensa_Id = lineaDtoIn.LoteDespensa_Id,
                        Cantidad = lineaDtoIn.Cantidad
                    });
                }
            }

            existingPedido.ListaPedidosPlatos = nuevasLineasPlatos;
            existingPedido.ListaPedidosLoteDespensa = nuevasLineasLotes;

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

        [HttpGet("ordenarPorFecha")]
        public async Task<ActionResult<IEnumerable<PedidoDtoOut>>> GetPetdidosOrdenados()
        {
            IEnumerable<Pedido> pedidos = await _pedidoRepository.GetAllAsync();

            pedidos = pedidos.OrderBy(pedido => pedido.Estado).ThenByDescending(pedido => pedido.Fecha_Hora);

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
                                IdIngrediente = ingrediente.Id,
                                Nombre = ingrediente.Nombre,
                                Descripcion = ingrediente.Descripcion,
                                Imagen = ingrediente.Imagen,

                                Alergenos = ingrediente.Alergenos.Select(alergeno => new AlergenoDtoOut
                                {
                                    IdAlergeno = alergeno.Id,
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
    }
}