using System.Text.Json.Serialization;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class OrganizacionEstadisticasDtoOut
{
    [JsonIgnore]
    public TipoEntidadEnum TipoEntidadEnum {get;set;}
    public string TipoEntidad => TipoEntidadEnum == TipoEntidadEnum.Asociacion ? "Asociación"
    : TipoEntidadEnum == TipoEntidadEnum.Fundacion ? "Fundación"
    : TipoEntidadEnum == TipoEntidadEnum.Federacion ? "Federación"
    : TipoEntidadEnum == TipoEntidadEnum.Confederacion ? "Confederación"
    : TipoEntidadEnum == TipoEntidadEnum.ONG ? "ONG"
    : "Entidad Religiosa";

    public int Total_Organizaciones {get; set;}
    public int Total_Beneficiarios{get; set;}
}