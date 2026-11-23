using System.Text.Json.Serialization;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class OrganizacionDtoOut
{
    public int Id_Usuario { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }
    public string Nombre_Comercial { get; set; }
    public string CIF { get; set; }
    public string Persona_Contacto { get; set; }
    public string Direccion { get; set; }
    public string Codigo_Postal { get; set; }
    public string Ciudad { get; set; }
    public string Provincia { get; set; }
    [JsonIgnore]
    public Rol Rol { get; set; }
    public string RolString => Rol == Rol.Organizacion
    ? "Organizacion"
    : "Hosteleria";
    public string NumeroRegistroAsociaciones{get;set;}
    public TipoEntidad TipoEntidad { get; set; }
    public int NumeroBeneficiarios{get;set;}
}
