using Mantel0API.Models;

namespace Mantel0API.Repository;

public interface IAlergenoRepository
{
    Task<IEnumerable<Alergeno>> GetAll();
    Task<Alergeno> GetById(int id);
    Task<int> Add(AlergenoDtoIn alergeno);
    Task Update(Alergeno alergeno);
    Task Delete(int id);
    Task InicializarDatos();
}