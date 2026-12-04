using Mantel0API.Models;

namespace Mantel0API.Repository;

public interface ILoteDespensaRepository
{
    Task<IEnumerable<LoteDespensa>> GetAll();
    Task<LoteDespensa> GetById(int id);
    Task<int> Add(LoteDespensa loteDespensa);
    Task Update(LoteDespensa loteDespensa);
    Task Delete(int id);
}