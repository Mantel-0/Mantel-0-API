using Mantel0API.Enums;
using Mantel0API.Models;
using Mantel0API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mantel0API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LoteDespensaController : ControllerBase
    {
        private static List<LoteDespensa> loteDespensa = new List<LoteDespensa>();

        private readonly ILoteDespensaRepository _loteDespensaRepository;
        private readonly IHosteleriaRepository _hosteleriaRepository;
        private readonly IIngredienteRepository _ingredienteRepository;

        public LoteDespensaController(ILoteDespensaRepository loteDespensaRepository, IHosteleriaRepository hosteleriaRepository, IIngredienteRepository ingredienteRepository)
        {
            this._loteDespensaRepository = loteDespensaRepository;
            this._hosteleriaRepository = hosteleriaRepository;
            this._ingredienteRepository = ingredienteRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoteDespensaDtoOut>>> GetLotesDespensa()
        {
            IEnumerable<LoteDespensa> listaLotes = await _loteDespensaRepository.GetAll();
            IEnumerable<LoteDespensaDtoOut> loteDespensaDtoOut = listaLotes.Select(lote => new LoteDespensaDtoOut
            {
                Id_LoteDespensa = lote.Id_LoteDespensa,
                UsuarioHosteleria = new HosteleriaDtoOut
                {
                    Id_Usuario = lote.Hosteleria_Id,
                    Email = lote.UsuarioHosteleria.Email,
                    Telefono = lote.UsuarioHosteleria.Telefono,
                    Fecha_Registro = lote.UsuarioHosteleria.Fecha_Registro,
                    Nombre_Comercial = lote.UsuarioHosteleria.Nombre_Comercial,
                    CIF = lote.UsuarioHosteleria.CIF,
                    Persona_Contacto = lote.UsuarioHosteleria.Persona_Contacto,
                    Direccion = lote.UsuarioHosteleria.Direccion,
                    Codigo_Postal = lote.UsuarioHosteleria.Codigo_Postal,
                    Ciudad = lote.UsuarioHosteleria.Ciudad,
                    Provincia = lote.UsuarioHosteleria.Provincia,
                    Rol = lote.UsuarioHosteleria.Rol,
                    Tipo_Establecimiento = lote.UsuarioHosteleria.Tipo_Establecimiento,
                    Horario_Apertura = lote.UsuarioHosteleria.Horario_Apertura,
                    Horario_Cierre = lote.UsuarioHosteleria.Horario_Cierre,
                    Latitud = lote.UsuarioHosteleria.Latitud,
                    Longitud = lote.UsuarioHosteleria.Longitud
                },
                Ingrediente = new IngredienteDtoOut
                {
                    IdIngrediente = lote.Ingrediente_Id,
                    Nombre = lote.Ingrediente.Nombre,
                    Descripcion = lote.Ingrediente.Descripcion,
                    Imagen = lote.Ingrediente.Imagen,
                    Alergenos = lote.Ingrediente.Alergenos.Select(a => new AlergenoDtoOut
                    {
                        IdAlergeno = a.Id,
                        Nombre = a.Nombre,
                        Descripcion = a.Descripcion
                    }).ToList()
                },
                Nombre = lote.Nombre,
                Cantidad_Inicial = lote.Cantidad_Inicial,
                Cantidad_Stock = lote.Cantidad_Stock,
                Fecha_Limite = lote.Fecha_Limite,
                EnumEstado =  (lote.Fecha_Limite < DateTime.Now && lote.Cantidad_Stock > 0) ? EstadoLote.Caducado
                : lote.Estado
            }).ToList();

            return Ok(loteDespensaDtoOut);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LoteDespensaDtoOut>> GetLoteById(int id)
        {
            if(id <= 0)
            {
                return BadRequest("Error: El ID debe ser mayor que cero");
            }

            LoteDespensa lote = await _loteDespensaRepository.GetById(id);

            if (lote == null)
            {
                return NotFound($"Error: No se encuentra el lote de la despensa con id {id}");
            }

            LoteDespensaDtoOut loteDtoOut = new LoteDespensaDtoOut
            {
                Id_LoteDespensa = lote.Id_LoteDespensa,
                UsuarioHosteleria = new HosteleriaDtoOut
                {
                    Id_Usuario = lote.Hosteleria_Id,
                    Email = lote.UsuarioHosteleria.Email,
                    Telefono = lote.UsuarioHosteleria.Telefono,
                    Fecha_Registro = lote.UsuarioHosteleria.Fecha_Registro,
                    Nombre_Comercial = lote.UsuarioHosteleria.Nombre_Comercial,
                    CIF = lote.UsuarioHosteleria.CIF,
                    Persona_Contacto = lote.UsuarioHosteleria.Persona_Contacto,
                    Direccion = lote.UsuarioHosteleria.Direccion,
                    Codigo_Postal = lote.UsuarioHosteleria.Codigo_Postal,
                    Ciudad = lote.UsuarioHosteleria.Ciudad,
                    Provincia = lote.UsuarioHosteleria.Provincia,
                    Rol = lote.UsuarioHosteleria.Rol,
                    Tipo_Establecimiento = lote.UsuarioHosteleria.Tipo_Establecimiento,
                    Horario_Apertura = lote.UsuarioHosteleria.Horario_Apertura,
                    Horario_Cierre = lote.UsuarioHosteleria.Horario_Cierre,
                    Latitud = lote.UsuarioHosteleria.Latitud,
                    Longitud = lote.UsuarioHosteleria.Longitud
                },
                Ingrediente = new IngredienteDtoOut
                {
                    IdIngrediente = lote.Ingrediente_Id,
                    Nombre = lote.Ingrediente.Nombre,
                    Descripcion = lote.Ingrediente.Descripcion,
                    Imagen = lote.Ingrediente.Imagen,
                    Alergenos = lote.Ingrediente.Alergenos.Select(a => new AlergenoDtoOut
                    {
                        IdAlergeno = a.Id,
                        Nombre = a.Nombre,
                        Descripcion = a.Descripcion
                    }).ToList()
                },
                Nombre = lote.Nombre,
                Cantidad_Inicial = lote.Cantidad_Inicial,
                Cantidad_Stock = lote.Cantidad_Stock,
                Fecha_Limite = lote.Fecha_Limite,
                EnumEstado =  (lote.Fecha_Limite < DateTime.Now && lote.Cantidad_Stock > 0) ? EstadoLote.Caducado
                : lote.Estado
            };

            return Ok(loteDtoOut);
        }

        [HttpPost]
        public async Task<ActionResult<LoteDespensaDtoOut>> CreateLoteDespensa([FromBody] LoteDespensaDtoIn loteDespensaDtoIn)
        {
            if(loteDespensaDtoIn == null)
            {
                return BadRequest("Error: Los datos del lote son obligatorios.");
            }

            if(loteDespensaDtoIn.Hosteleria_Id <= 0 || loteDespensaDtoIn.Ingrediente_Id <= 0)
            {
                return BadRequest("Error: Los IDs de hosteleria e ingrediente deben ser mayores que 0");
            }

            Hosteleria hosteleria = await _hosteleriaRepository.GetByIdAsync(loteDespensaDtoIn.Hosteleria_Id);

            if(hosteleria == null)
            {
                return BadRequest($"Error: No se encuentra el establecimiento de hosteleria con Id {loteDespensaDtoIn.Hosteleria_Id}");
            }

            Ingrediente ingrediente = await _ingredienteRepository.GetById(loteDespensaDtoIn.Ingrediente_Id);

            if(ingrediente == null)
            {
                return BadRequest($"Error: No se encuentra el ingrediente con Id {loteDespensaDtoIn.Ingrediente_Id}");
            }

            if(loteDespensaDtoIn.Fecha_Limite < DateTime.Now)
            {
                return BadRequest("Error: No se puede introducir una fecha anterior a la actual");
            }

            LoteDespensa lote = new LoteDespensa
            {
                Hosteleria_Id = loteDespensaDtoIn.Hosteleria_Id,
                Ingrediente_Id = loteDespensaDtoIn.Ingrediente_Id,
                Nombre = loteDespensaDtoIn.Nombre,
                Cantidad_Inicial = loteDespensaDtoIn.Cantidad_Inicial,
                Cantidad_Stock = loteDespensaDtoIn.Cantidad_Inicial,
                Fecha_Limite = loteDespensaDtoIn.Fecha_Limite,
                Estado = EstadoLote.Disponible
            };

            int idLote = await _loteDespensaRepository.Add(lote);

            LoteDespensa loteDespensaCreado = await _loteDespensaRepository.GetById(idLote);

            LoteDespensaDtoOut loteDtoOut = new LoteDespensaDtoOut
            {
                Id_LoteDespensa = idLote,
                UsuarioHosteleria = new HosteleriaDtoOut
                {
                    Id_Usuario = loteDespensaCreado.Hosteleria_Id,
                    Email = loteDespensaCreado.UsuarioHosteleria.Email,
                    Telefono = loteDespensaCreado.UsuarioHosteleria.Telefono,
                    Fecha_Registro = loteDespensaCreado.UsuarioHosteleria.Fecha_Registro,
                    Nombre_Comercial = loteDespensaCreado.UsuarioHosteleria.Nombre_Comercial,
                    CIF = loteDespensaCreado.UsuarioHosteleria.CIF,
                    Persona_Contacto = loteDespensaCreado.UsuarioHosteleria.Persona_Contacto,
                    Direccion = loteDespensaCreado.UsuarioHosteleria.Direccion,
                    Codigo_Postal = loteDespensaCreado.UsuarioHosteleria.Codigo_Postal,
                    Ciudad = loteDespensaCreado.UsuarioHosteleria.Ciudad,
                    Provincia = loteDespensaCreado.UsuarioHosteleria.Provincia,
                    Rol = loteDespensaCreado.UsuarioHosteleria.Rol,
                    Tipo_Establecimiento = loteDespensaCreado.UsuarioHosteleria.Tipo_Establecimiento,
                    Horario_Apertura = loteDespensaCreado.UsuarioHosteleria.Horario_Apertura,
                    Horario_Cierre = loteDespensaCreado.UsuarioHosteleria.Horario_Cierre,
                    Latitud = loteDespensaCreado.UsuarioHosteleria.Latitud,
                    Longitud = loteDespensaCreado.UsuarioHosteleria.Longitud
                },
                Ingrediente = new IngredienteDtoOut
                {
                    IdIngrediente = loteDespensaCreado.Ingrediente_Id,
                    Nombre = loteDespensaCreado.Ingrediente.Nombre,
                    Descripcion = loteDespensaCreado.Ingrediente.Descripcion,
                    Imagen = loteDespensaCreado.Ingrediente.Imagen,
                    Alergenos = loteDespensaCreado.Ingrediente.Alergenos.Select(a => new AlergenoDtoOut
                    {
                        IdAlergeno = a.Id,
                        Nombre = a.Nombre,
                        Descripcion = a.Descripcion
                    }).ToList()
                },
                Nombre = loteDespensaCreado.Nombre,
                Cantidad_Inicial = loteDespensaCreado.Cantidad_Inicial,
                Cantidad_Stock = loteDespensaCreado.Cantidad_Stock,
                Fecha_Limite = loteDespensaCreado.Fecha_Limite,
                EnumEstado = loteDespensaCreado.Estado
            };

            return CreatedAtAction(nameof(GetLoteById), new { id = idLote }, loteDtoOut);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateLoteDespensa(int id, [FromBody] LoteDespensaDtoIn loteDespensaDtoIn)
        {
            if(id <= 0)
            {
                return BadRequest("Error: El ID debe ser mayor que cero");
            }

            LoteDespensa existingLote = await _loteDespensaRepository.GetById(id);

            if (existingLote == null)
            {
                return NotFound($"Error: No se encuentra el lote con el id {id}");
            }

            Hosteleria hosteleria = await _hosteleriaRepository.GetByIdAsync(loteDespensaDtoIn.Hosteleria_Id);

            if(hosteleria == null)
            {
                return BadRequest($"Error: No se encuentra el establecimiento de hosteleria con Id {loteDespensaDtoIn.Hosteleria_Id}");
            }

            Ingrediente ingrediente = await _ingredienteRepository.GetById(loteDespensaDtoIn.Ingrediente_Id);

            if(ingrediente == null)
            {
                return BadRequest($"Error: No se encuentra el ingrediente con Id {loteDespensaDtoIn.Ingrediente_Id}");
            }

            if(loteDespensaDtoIn.Fecha_Limite < DateTime.Now)
            {
                return BadRequest("Error: No se puede introducir una fecha anterior a la actual");
            }

            int unidadesYaPedidas = existingLote.Cantidad_Inicial - existingLote.Cantidad_Stock;

            if(loteDespensaDtoIn.Cantidad_Inicial < unidadesYaPedidas)
            {
                return BadRequest($"Error: No se puede reducir la cantidad inicial a {loteDespensaDtoIn.Cantidad_Inicial} porque ya se han pedido {unidadesYaPedidas} unidades.");
            }

            existingLote.Hosteleria_Id = loteDespensaDtoIn.Hosteleria_Id;
            existingLote.Ingrediente_Id = loteDespensaDtoIn.Ingrediente_Id;
            existingLote.Nombre = loteDespensaDtoIn.Nombre;
            existingLote.Cantidad_Inicial = loteDespensaDtoIn.Cantidad_Inicial;
            existingLote.Cantidad_Stock = loteDespensaDtoIn.Cantidad_Inicial - unidadesYaPedidas;
            existingLote.Fecha_Limite = loteDespensaDtoIn.Fecha_Limite;

            if (existingLote.Cantidad_Stock == 0)
            {
                existingLote.Estado = EstadoLote.Agotado;
            }
            else
            {
                existingLote.Estado = EstadoLote.Disponible;
            }

            await _loteDespensaRepository.Update(existingLote);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteLote(int id)
        {
            if(id <= 0)
            {
                return BadRequest("Error: El ID debe ser mayor que cero");
            }

            LoteDespensa loteDespensa = await _loteDespensaRepository.GetById(id);

            if(loteDespensa == null)
            {
                return NotFound($"Error: No se encuentra el lote de la despensa con id {id}");
            }

            await _loteDespensaRepository.Delete(id);

            return NoContent();
        }
    }
}