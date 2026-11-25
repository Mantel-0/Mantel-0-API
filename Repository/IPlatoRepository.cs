using Mantel0Api.Models;

namespace Mantel0Api.Repository;

public interface IPlatoRepository
{
    Task<IEnumerable<Plato>> GetAllAsync();
    Task<Plato> GetByIdAsync(int id);
    Task<int> AddAsync(Plato plato);
    Task UpdateAsync(Plato plato);
    Task DeleteAsync(int id);
}