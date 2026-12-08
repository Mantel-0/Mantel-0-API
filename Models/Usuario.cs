using Mantel0API.Enums;

namespace Mantel0API.Models;

public abstract class Usuario
{
    public int Id_Usuario { get; set; }
    public string Email { get; set; } //in y out
    public string Password { get; set; } // in
    public string Telefono { get; set; } // in y out
    public DateTime Fecha_Registro { get; set; } = DateTime.Now;
    public string Nombre_Comercial { get; set; } // in y out
    public string CIF { get; set; } // in y out
    public string Persona_Contacto { get; set; } // in y out
    public string Direccion { get; set; } // in y out
    public string Codigo_Postal { get; set; } // in y out
    public string Ciudad { get; set; } // in y out
    public string Provincia { get; set; } // in y out
    public RolEnum Rol { get; set; } // in

    public Usuario() {}

    public Usuario(string _email, string _password, string _telefono, DateTime _fecha_Registro, string _nombre_Comercial, string _CIF, string _persona_Contacto, string _direccion, string _codigo_Postal, string _ciudad, string _provincia, RolEnum _rol)
    {
        this.Email = _email;
        this.Password = _password;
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
    }
}