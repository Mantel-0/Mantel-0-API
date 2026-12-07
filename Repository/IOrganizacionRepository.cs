using Mantel0API.Models;

namespace Mantel0API.Repository;

public interface IOrganizacionRepository
{
    Task<IEnumerable<Organizacion>> GetAll();
    Task<Organizacion> GetById(int id);
    Task<int> Add(Organizacion organizacion);
    Task Update(Organizacion organizacion);
    Task Delete(int id);
    Task InicializarDatos();
    Task<bool> ExisteOrganizacionAsync(int idUsuario);
    Task<IEnumerable<OrganizacionEstadisticasDtoOut>> GetEstadisticasAsync();
}