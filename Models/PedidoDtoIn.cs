using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Mantel0API.Enums;

namespace Mantel0API.Models;

public class PedidoDtoIn
{
    [Required(ErrorMessage = "El id del usuario organización es obligatorio.")]
    public int UsuarioOrganizacion_Id {get; set;}

    public PedidoDtoIn()
    {
        
    }

    public PedidoDtoIn(int _usuarioOrganizacion_Id)
    {
        this.UsuarioOrganizacion_Id = _usuarioOrganizacion_Id;
    }
}