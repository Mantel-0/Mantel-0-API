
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
    public Rol Rol { get; set; }
    public TipoEstablecimiento Tipo_Establecimiento { get; set; }
    public string Horario_Apertura { get; set; }
    public string Horario_Cierre { get; set; }
    public decimal Latitud { get; set; }
    public decimal Longitud { get; set; }

    public HosteleriaDtoOut() { }

    public HosteleriaDtoOut(int _id_Usuario, string _email, string _telefono, DateTime _fecha_Registro, string _nombre_Comercial, string _CIF, string _persona_Contacto, string _direccion, string _codigo_Postal, string _ciudad, string _provincia, Rol _rol, TipoEstablecimiento _tipo_Establecimiento, string _horario_Apertura, string _horario_Cierre, decimal _latitud, decimal _longitud)
    {
        this.Id_Usuario = _id_Usuario;
        this.Email = _email;
        this.Telefono = _telefono;
        this.Fecha_Registro = _fecha_Registro;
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
