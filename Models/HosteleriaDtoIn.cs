
using System.ComponentModel.DataAnnotations;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class HosteleriaDtoIn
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

    [Required(ErrorMessage = "El rol es obligatorio.")]
    public Rol Rol { get; set; }

    [Required(ErrorMessage = "El tipo de establecimiento es obligatorio.")]
    public TipoEstablecimiento Tipo_Establecimiento { get; set; }

    [Required(ErrorMessage = "El horario de apertura es obligatorio.")]
    public string Horario_Apertura { get; set; }

    [Required(ErrorMessage = "El horario de cierre es obligatorio.")]
    public string Horario_Cierre { get; set; }

    [Range(-90, 90, ErrorMessage = "La latitud debe estar entre -90 y 90.")]
    public decimal Latitud { get; set; }

    [Range(-180, 180, ErrorMessage = "La longitud debe estar entre -180 y 180.")]
    public decimal Longitud { get; set; }

    public HosteleriaDtoIn() { }

    public HosteleriaDtoIn(string _email, string _password, string _telefono, string _nombre_Comercial, string _CIF, string _persona_Contacto, string _direccion, string _codigo_Postal, string _ciudad, string _provincia, Rol _rol, TipoEstablecimiento _tipo_Establecimiento, string _horario_Apertura, string _horario_Cierre, decimal _latitud, decimal _longitud)
    {
        this.Email = _email;
        this.Password = _password;
        this.Telefono = _telefono;
        this.Nombre_Comercial = _nombre_Comercial;
        this.CIF = _CIF;
        this.Persona_Contacto = _persona_Contacto;
        this.Direccion = _direccion;
        this.Codigo_Postal = _codigo_Postal;
        this.Ciudad = _ciudad;
        this.Provincia = _provincia;
        this.Rol = _rol;
        this.Tipo_Establecimiento = _tipo_Establecimiento;
        this.Horario_Apertura = _horario_Apertura;
        this.Horario_Cierre = _horario_Cierre;
        this.Latitud = _latitud;
        this.Longitud = _longitud;
    }
}