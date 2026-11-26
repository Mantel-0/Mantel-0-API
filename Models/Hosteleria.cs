using System.ComponentModel.DataAnnotations;
using Mantel0API.Enums;
using Microsoft.AspNetCore.Identity;

namespace Mantel0API.Models;

public class Hosteleria : Usuario
{
    public TipoEstablecimientoEnum Tipo_Establecimiento {get; set;} // in y out
    public string Horario_Apertura {get; set;} // in y out
    public string Horario_Cierre {get; set;} // in y out
    public decimal Latitud {get; set;} // in
    public decimal Longitud {get; set;} // in

    public Hosteleria() {}

    public Hosteleria(string _email, string _password, string _telefono, DateTime _fecha_Registro, string _nombre_Comercial, string _CIF, string _persona_Contacto, string _direccion, string _codigo_Postal, string _ciudad, string _provincia, RolEnum _rol, TipoEstablecimientoEnum _tipo_Establecimiento, string _horario_Apertura, string _horario_Cierre, decimal _latitud, decimal _longitud) : base(_email, _password, _telefono, _fecha_Registro, _nombre_Comercial, _CIF, _persona_Contacto, _direccion, _codigo_Postal, _ciudad, _provincia, _rol)
    {
        this.Tipo_Establecimiento = _tipo_Establecimiento;
        this.Horario_Apertura = _horario_Apertura;
        this.Horario_Cierre = _horario_Cierre;
        this.Latitud = _latitud;
        this.Longitud = _longitud;
    }
}