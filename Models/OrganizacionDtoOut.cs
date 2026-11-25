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
    [JsonIgnore]
    public TipoEntidad TipoEntidad { get; set; }

    public string TipoEntidadString => TipoEntidad == TipoEntidad.Asociacion ? "Asociacion" :
    TipoEntidad == TipoEntidad.Fundacion ? "Fundación":
    TipoEntidad == TipoEntidad.Federacion ? "Federación":
    TipoEntidad == TipoEntidad.Confederacion ? "Condeferación":
    TipoEntidad == TipoEntidad.ONG ? "ONG":
    "Entidad Religiosa";    
    public int NumeroBeneficiarios{get;set;}
}
