using Mantel0API.Models;

namespace Mantel0API.Repository;

public interface IIngredienteRepository
{
    Task<IEnumerable<Ingrediente>> GetAll();
    Task<Ingrediente> GetById(int id);
    Task<int> Add(Ingrediente ingrediente);
    Task Update(Ingrediente ingrediente);
    Task Delete(int id);
    Task<IEnumerable<Ingrediente>> GetByAlergeno(int idAlergeno);
}