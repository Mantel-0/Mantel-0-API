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

        private readonly ILoteDespensaRepository _repository;

        public LoteDespensaController(ILoteDespensaRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoteDespensa>>> GetLotesDespensa()
        {
            IEnumerable<LoteDespensa> listaLotes = await _repository.GetAll();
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
                    Id = lote.Ingrediente_Id,
                    Nombre = lote.Ingrediente.Nombre,
                    Descripcion = lote.Ingrediente.Descripcion,
                    Imagen = lote.Ingrediente.Imagen,
                    Alergenos = lote.Ingrediente.Alergenos.Select(a => new AlergenoDtoOut
                    {
                        Id = a.Id,
                        Nombre = a.Nombre,
                        Descripcion = a.Descripcion
                    }).ToList()
                },
                Nombre = lote.Nombre,
                Cantidad_Inicial = lote.Cantidad_Inicial,
                Cantidad_Stock = lote.Cantidad_Stock,
                Fecha_Limite = lote.Fecha_Limite,
                EnumEstado = lote.Estado
            }).ToList();

            return Ok(loteDespensaDtoOut);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LoteDespensa>> GetLoteById(int id)
        {
            LoteDespensa lote = await _repository.GetById(id);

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
                    Id = lote.Ingrediente_Id,
                    Nombre = lote.Ingrediente.Nombre,
                    Descripcion = lote.Ingrediente.Descripcion,
                    Imagen = lote.Ingrediente.Imagen,
                    Alergenos = lote.Ingrediente.Alergenos.Select(a => new AlergenoDtoOut
                    {
                        Id = a.Id,
                        Nombre = a.Nombre,
                        Descripcion = a.Descripcion
                    }).ToList()
                },
                Nombre = lote.Nombre,
                Cantidad_Inicial = lote.Cantidad_Inicial,
                Cantidad_Stock = lote.Cantidad_Stock,
                Fecha_Limite = lote.Fecha_Limite,
                EnumEstado = lote.Estado
            };

            return Ok(loteDtoOut);
        }
    }
}