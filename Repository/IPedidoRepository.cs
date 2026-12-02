using Mantel0API.Models;

namespace Mantel0API.Repository;

public interface IPedidoRepository
{
    Task<IEnumerable<Pedido>> GetAllAsync();
    Task<Pedido> GetByIdAsync(int id);
    Task<int> AddAsync(Pedido pedido);
    Task UpdateAsync(Pedido pedido);
    Task DeleteAsync(int id);
}