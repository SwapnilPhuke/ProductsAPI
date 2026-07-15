using ProductsAPI.Application.DTOs.Common;
using ProductsAPI.Application.DTOs.Items;

namespace ProductsAPI.Application.Interfaces;

public interface IItemService
{
    Task<PagedResultDto<ItemDto>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<IEnumerable<ItemDto>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<ItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ItemDto> CreateAsync(CreateItemDto dto, CancellationToken cancellationToken = default);
    Task<ItemDto> UpdateAsync(int id, UpdateItemDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
