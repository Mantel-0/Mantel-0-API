using Mantel0API.Enums;
using Mantel0API.Models;

namespace Mantel0API.Repository;

public interface IPlatoRepository
{
    Task<IEnumerable<Plato>> GetAllAsync();
    Task<Plato> GetByIdAsync(int id);
    Task<int> AddAsync(Plato plato);
    Task UpdateAsync(Plato plato);
    Task DeleteAsync(int id);
    Task <IEnumerable<PlatoEstadisticasDtoOut>> GetTopPlatosMasRescatadosAsync(int top = 5);
    Task<IEnumerable<Plato>> GetByHosteleriaAsync(int idHosteleria);
    Task<IEnumerable<Plato>> GetByAlergenoAsync(int idAlergeno);
    Task<IEnumerable<Plato>> GetByEstadoAsync(EstadoEnum estado);
}