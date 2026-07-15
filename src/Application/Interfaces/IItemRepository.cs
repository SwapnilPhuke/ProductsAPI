using ProductsAPI.Domain.Entities;

namespace ProductsAPI.Application.Interfaces;

public interface IItemRepository
{
    Task<IEnumerable<Item>> GetAllByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Item>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
    Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Item> AddAsync(Item item, CancellationToken cancellationToken = default);
    Task UpdateAsync(Item item, CancellationToken cancellationToken = default);
    Task DeleteAsync(Item item, CancellationToken cancellationToken = default);
}
