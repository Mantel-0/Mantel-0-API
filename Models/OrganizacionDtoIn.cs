
using System.ComponentModel.DataAnnotations;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class OrganizacionDtoIn
{
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    [StringLength(100)]
    public string Email { get; set; }

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(255, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 255 caracteres.")]
    public string Password { get; set; }

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(15)]
    public string Telefono { get; set; }

    [Required(ErrorMessage = "El nombre comercial es obligatorio.")]
    [StringLength(100)]
    public string Nombre_Comercial { get; set; }

    [Required(ErrorMessage = "El CIF es obligatorio.")]
    [StringLength(9, MinimumLength = 9)]
    public string CIF { get; set; }

    [Required(ErrorMessage = "La persona de contacto es obligatoria.")]
    [StringLength(120)]
    public string Persona_Contacto { get; set; }

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(100)]
    public string Direccion { get; set; }

    [Required(ErrorMessage = "El código postal es obligatorio.")]
    [StringLength(5, MinimumLength = 5)]
    public string Codigo_Postal { get; set; }

    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    [StringLength(100)]
    public string Ciudad { get; set; }

    [Required(ErrorMessage = "La provincia es obligatoria.")]
    [StringLength(100)]
    public string Provincia { get; set; }

    [Required(ErrorMessage = "El tipo de establecimiento es obligatorio.")]
    public TipoEstablecimiento Tipo_Establecimiento { get; set; }

    [Required(ErrorMessage = "El número de registro de asociaciones es obligatorio.")]
    public string NumeroRegistroAsociaciones { get; set; }

    [Required(ErrorMessage = "El tipo de entidad es obligatorio.")]
    public TipoEntidad TipoEntidad { get; set; }

    public int NumeroBeneficiarios{get;set;}
}