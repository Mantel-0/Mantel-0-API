namespace Mantel0API.Models;

public class HosteleriaEstadisticasDtoOut
{
    public int Id_Usuario { get; set; }
    public string Nombre_Comercial { get; set; }
    public int Total_Platos { get; set; }
    public int Total_Raciones_Ofrecidas { get; set; }
    public int Total_Raciones_Rescatadas { get; set; }
    public int Total_Lotes { get; set; }
    public int Total_Lotes_Ofrecidos { get; set; }
    public int Total_Lotes_Rescatados { get; set; }
    public int Stock_Platos_Disponible { get; set; }
    public int Stock_Lotes_Disponible { get; set; }
}