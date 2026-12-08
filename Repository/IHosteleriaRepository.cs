using Mantel0API.Models;

namespace Mantel0API.Repository;

public interface IHosteleriaRepository
{
    Task<IEnumerable<Hosteleria>> GetAllAsync();
    Task<Hosteleria> GetByIdAsync(int id);
    Task<int> AddAsync(Hosteleria hosteleria);
    Task UpdateAsync(Hosteleria hosteleria);
    Task DeleteAsync(int id);
    Task<bool> ExisteHosteleriaAsync(int idUsuario);
    Task<IEnumerable<HosteleriaEstadisticasDtoOut>> GetEstadisticasAsync();
}