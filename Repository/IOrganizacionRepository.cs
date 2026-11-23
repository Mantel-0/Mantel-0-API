using Mantel0API.Models;

namespace Mantel0API.Repository;

public interface IOrganizacionRepository
{
    Task<IEnumerable<Organizacion>> GetAll();
    Task<Organizacion> GetById(int id);
    Task<int> Add(OrganizacionDtoIn organizacion);
    Task Update(OrganizacionDtoIn organizacion);
    Task Delete(int id);
    Task InicializarDatos();
}