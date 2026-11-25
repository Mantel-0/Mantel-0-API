using Mantel0API.Enums;
namespace Mantel0API.Models;

public class Organizacion : Usuario
{
    public string NumeroRegistroAsociaciones{get;set;}
    public TipoEntidadEnum TipoEntidad{get;set;}
    public int NumeroBeneficiarios{get;set;}

    public Organizacion()
    {
        
    }

    public Organizacion(string _email, string _password, string _telefono, DateTime _fecha_Registro, string _nombre_Comercial, string _CIF, string _persona_Contacto, string _direccion, string _codigo_Postal, string _ciudad, string _provincia, RolEnum _rol, string _numeroRegistroAsociaciones, TipoEntidadEnum _tipoEntidad, int _numeroBeneficiarios) : base(_email, _password, _telefono, _fecha_Registro, _nombre_Comercial, _CIF, _persona_Contacto, _direccion, _codigo_Postal, _ciudad, _provincia, _rol)
    {
        this.NumeroRegistroAsociaciones = _numeroRegistroAsociaciones;
        this.TipoEntidad = _tipoEntidad;
        this.NumeroBeneficiarios = _numeroBeneficiarios;
    }
}