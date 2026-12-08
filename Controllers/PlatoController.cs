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
        private readonly IIngredienteRepository _ingredienteRepository;
        private readonly IAlergenoRepository _alergenoRepository;

        public PlatoController(IPlatoRepository platoRepository, IHosteleriaRepository hosteleriaRepository, IIngredienteRepository ingredienteRepository, IAlergenoRepository alergenoRepository)
        {
            this._platoRepository = platoRepository;
            this._hosteleriaRepository = hosteleriaRepository;
            this._ingredienteRepository = ingredienteRepository;
            this._alergenoRepository = alergenoRepository;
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

            return Ok(platoDtoOut);
        }

        [HttpPost]
        public async Task<ActionResult<PlatoDtoOut>> CreatePlato([FromBody] PlatoDtoIn platoDtoIn)
        {
            if (platoDtoIn == null)
            {
                return BadRequest("Error: Los datos del plato son obligatorios");
            }

            bool existeHosteleria = await _hosteleriaRepository.ExisteHosteleriaAsync(platoDtoIn.UsuarioHosteleria_Id);

            if (!existeHosteleria)
            {
                return BadRequest($"Error: la hosteleria con id {platoDtoIn.UsuarioHosteleria_Id} no existe en nuestra base de datos.");
            }

            if(platoDtoIn.Ingredientes == null || !platoDtoIn.Ingredientes.Any())
            {
                return BadRequest("Error: La lista de ingredientes no puede estar vacía.");
            }

            if (platoDtoIn.Ingredientes != null)
            {
                foreach (int idIngrediente in platoDtoIn.Ingredientes)
                {
                    if (idIngrediente <= 0)
                    {
                        return BadRequest("Error: El id del ingrediente debe ser mayor que 0");
                    }

                    Ingrediente ingrediente = await _ingredienteRepository.GetById(idIngrediente);
                    if (ingrediente == null)
                    {
                        return BadRequest($"Error: No se encuentra el ingrediente con id {idIngrediente}");
                    }
                }
            }

            DateOnly fechaActual = DateOnly.FromDateTime(DateTime.Now);
            if (platoDtoIn.Estado == EstadoEnum.Disponible)
            {
                fechaActual = fechaActual.AddDays(1);
            }
            else if (platoDtoIn.Estado == EstadoEnum.Congelado)
            {
                fechaActual = fechaActual.AddDays(3);
            }

            Plato plato = new Plato
            {
                UsuarioHosteleria_Id = platoDtoIn.UsuarioHosteleria_Id,
                Nombre = platoDtoIn.Nombre,
                Descripcion = platoDtoIn.Descripcion,
                Imagen = platoDtoIn.Imagen,
                Cantidad_Inicial = platoDtoIn.Cantidad_Inicial,
                Cantidad_Stock = platoDtoIn.Cantidad_Inicial,
                Fecha_Limite = fechaActual,
                Estado = platoDtoIn.Estado,
                Ingredientes = platoDtoIn.Ingredientes.Select(ingrediente => new Ingrediente
                {
                    Id = ingrediente
                }).ToList()
            };

            int idPlato = await _platoRepository.AddAsync(plato);

            Plato platoCreado = await _platoRepository.GetByIdAsync(idPlato);

            PlatoDtoOut platoDtoOut = new PlatoDtoOut
            {
                Id_Plato = idPlato,
                UsuarioHosteleria_Id = platoCreado.UsuarioHosteleria_Id,
                Nombre = platoCreado.Nombre,
                Descripcion = platoCreado.Descripcion,
                Imagen = platoCreado.Imagen,
                Cantidad_Inicial = platoCreado.Cantidad_Inicial,
                Cantidad_Stock = platoCreado.Cantidad_Stock,
                Fecha_Limite = platoCreado.Fecha_Limite,
                EstadoEnum = platoCreado.Estado,
                Ingredientes = platoCreado.Ingredientes.Select(ingrediente => new IngredienteDtoOut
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

            return CreatedAtAction(nameof(GetPlato), new { id = idPlato }, platoDtoOut);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdatePlato(int id, [FromBody] PlatoDtoIn platoDtoIn)
        {
            if (id <= 0)
            {
                return BadRequest("Error: El id debe ser mayor que cero");
            }
            if (platoDtoIn == null)
            {
                return BadRequest("Error: Los datos del plato son obligatorios.");
            }

            bool existeHosteleria = await _hosteleriaRepository.ExisteHosteleriaAsync(platoDtoIn.UsuarioHosteleria_Id);

            if (!existeHosteleria)
            {
                return BadRequest($"Error: la hosteleria con id {platoDtoIn.UsuarioHosteleria_Id} no existe en nuestra base de datos.");
            }

            Plato existingPlato = await _platoRepository.GetByIdAsync(id);

            if (existingPlato == null)
            {
                return NotFound($"Error: No se encuentra un plato con id {id}.");
            }

            if(platoDtoIn.Ingredientes == null || !platoDtoIn.Ingredientes.Any())
            {
                return BadRequest("Error: La lista de ingredientes no puede estar vacía.");
            }

            if (platoDtoIn.Ingredientes != null)
            {
                foreach (int idIngrediente in platoDtoIn.Ingredientes)
                {
                    if (idIngrediente <= 0)
                    {
                        return BadRequest("Error: El id del ingrediente debe ser mayor que 0");
                    }

                    Ingrediente ingrediente = await _ingredienteRepository.GetById(idIngrediente);
                    if (ingrediente == null)
                    {
                        return BadRequest($"Error: No se encuentra el ingrediente con id {idIngrediente}");
                    }
                }
            }

            if (platoDtoIn.Estado == EstadoEnum.Disponible && existingPlato.Estado != EstadoEnum.Disponible)
            {
                return BadRequest($"Error: No se puede volver al estado Disponible si ya está Congelado");
            }

            if (platoDtoIn.Estado == EstadoEnum.Congelado && existingPlato.Estado == EstadoEnum.Disponible)
            {
                existingPlato.Fecha_Limite = existingPlato.Fecha_Limite.AddDays(3);
            }

            existingPlato.Id_Plato = id;
            existingPlato.UsuarioHosteleria_Id = platoDtoIn.UsuarioHosteleria_Id;
            existingPlato.Nombre = platoDtoIn.Nombre;
            existingPlato.Descripcion = platoDtoIn.Descripcion;
            existingPlato.Imagen = platoDtoIn.Imagen;
            existingPlato.Cantidad_Inicial = platoDtoIn.Cantidad_Inicial;
            existingPlato.Estado = platoDtoIn.Estado;
            existingPlato.Ingredientes = platoDtoIn.Ingredientes.Select(idIngrediente => new Ingrediente
            {
                Id = idIngrediente
            }).ToList();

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

        [HttpGet("mas-rescatados")]
        public async Task<ActionResult<IEnumerable<PlatoEstadisticasDtoOut>>> getTopMasRescatados([FromQuery] int top = 5)
        {
            if(top <= 0)
            {
                return BadRequest("Error: El parámetro top debe ser mayor que cero");
            }

            IEnumerable<PlatoEstadisticasDtoOut> topMasRescatados = await _platoRepository.GetTopPlatosMasRescatadosAsync(top);
            return Ok(topMasRescatados);
        }
        
        [HttpGet("hosteleria")]
        public async Task<ActionResult<IEnumerable<PlatoDtoOut>>> GetPlatosByHosteleria([FromQuery] int idHosteleria)
        {
            if (idHosteleria <= 0)
            {
                return BadRequest("El ID de la hostelería debe ser mayor que cero.");
            }

            bool existeHosteleria = await _hosteleriaRepository.ExisteHosteleriaAsync(idHosteleria);

            if (!existeHosteleria)
            {
                return NotFound($"Error: No se encuentra la hostelería con id {idHosteleria}.");
            }

            IEnumerable<Plato> platos = await _platoRepository.GetByHosteleriaAsync(idHosteleria);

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
            });

            return Ok(platosDtoOut);
        }

        [HttpGet("alergeno")]
        public async Task<ActionResult<IEnumerable<PlatoDtoOut>>> GetPlatosByAlergeno([FromQuery] int idAlergeno)
        {
            if (idAlergeno <= 0)
            {
                return BadRequest("El ID del alérgeno debe ser mayor que cero.");
            }

            Alergeno alergeno = await _alergenoRepository.GetById(idAlergeno);

            if (alergeno == null)
            {
                return NotFound($"Error: No se encuentra el alérgeno con id {idAlergeno}.");
            }

            IEnumerable<Plato> platos = await _platoRepository.GetByAlergenoAsync(idAlergeno);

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
            });

            return Ok(platosDtoOut);
        }

        [HttpGet("estado")]
        public async Task<ActionResult<IEnumerable<PlatoDtoOut>>> GetPlatosByEstado([FromQuery] string estado)
        {
            if (!Enum.TryParse<EstadoEnum>(estado, true, out EstadoEnum estadoEnum)
                || !Enum.IsDefined(typeof(EstadoEnum), estadoEnum))
            {
                return BadRequest("Error: El estado indicado no es válido. Los estados permitidos son Disponible, Congelado y Agotado.");
            }

            IEnumerable<Plato> platos = await _platoRepository.GetByEstadoAsync(estadoEnum);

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
            });

            return Ok(platosDtoOut);
        }

        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<PlatoDtoOut>>> BuscarPlatosPorNombre([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return BadRequest("Error: Debes indicar un término de búsqueda.");
            }

            IEnumerable<Plato> platos = await _platoRepository.GetAllAsync();
            IEnumerable<PlatoDtoOut> platosResultado = platos
                .Where(plato => plato.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .Select(plato => new PlatoDtoOut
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
                }).ToList();

            return Ok(platosResultado);
        }

        [HttpGet("ordenarPorFechaYNombre")]
        public async Task<ActionResult<IEnumerable<PlatoDtoOut>>> GetPlatosOrdenados([FromQuery] string? nombre, DateOnly? fecha)
        {
            IEnumerable<Plato> platos = await _platoRepository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                platos = platos.Where(plato => plato.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));
            }

            if (fecha.HasValue)
            {
                platos = platos.Where(plato => plato.Fecha_Limite == fecha.Value);
            }

            platos = platos.OrderBy(plato => plato.Fecha_Limite).ThenBy(plato => plato.Nombre);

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
            });

            return Ok(platosDtoOut);
        }
    }
}