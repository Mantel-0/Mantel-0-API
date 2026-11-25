using System.Text.Json.Serialization;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class HosteleriaDtoOut
{
    public int Id_Usuario { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }
    public DateTime Fecha_Registro { get; set; }
    public string Nombre_Comercial { get; set; }
    public string CIF { get; set; }
    public string Persona_Contacto { get; set; }
    public string Direccion { get; set; }
    public string Codigo_Postal { get; set; }
    public string Ciudad { get; set; }
    public string Provincia { get; set; }
    [JsonIgnore]
    public RolEnum RolEnum { get; set; }
    public string Rol => RolEnum == RolEnum.Hosteleria
    ? "Hosteleria"
    : "Organización";
    public TipoEstablecimientoEnum Tipo_Establecimiento { get; set; }
    public string Horario_Apertura { get; set; }
    public string Horario_Cierre { get; set; }
    public decimal Latitud { get; set; }
    public decimal Longitud { get; set; }
}
