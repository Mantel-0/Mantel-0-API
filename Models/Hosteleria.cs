namespace Models;

public class Hosteleria : Usuario
{
    public int Id_UsuarioHosteleria {get; set;}
    public string Nombre_Comercial {get; set;}
    public string CIF {get; set;}
    public TipoEstablecimiento Tipo_Establecimiento {get; set;}
    public string Persona_Contacto {get; set;}
    public string Horario_Apertura {get; set;}
    public string Horario_Cierre {get; set;}
    public string Direccion {get; set;}
    public string Codigo_Postal {get; set;}
    public string Ciudad {get; set;}
    public string Provincia {get; set;}
    public int Latitud {get; set;}
    public int Longitud {get; set;}
}