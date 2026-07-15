using AutoMapper;
using Microsoft.Extensions.Logging;
using ProductsAPI.Application.DTOs.Common;
using ProductsAPI.Application.DTOs.Items;
using ProductsAPI.Application.Interfaces;
using ProductsAPI.Domain.Entities;
using ProductsAPI.Domain.Exceptions;

namespace ProductsAPI.Application.Services;

public class ItemService : IItemService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ItemService> _logger;

    public ItemService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ItemService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResultDto<ItemDto>> GetAllAsync(
        int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.Items.GetAllAsync(pageNumber, pageSize, cancellationToken);
        var totalCount = await _unitOfWork.Items.GetCountAsync(cancellationToken);

        return new PagedResultDto<ItemDto>
        {
            Items = _mapper.Map<IEnumerable<ItemDto>>(items),
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<IEnumerable<ItemDto>> GetByProductIdAsync(
        int productId, CancellationToken cancellationToken = default)
    {
        var exists = await _unitOfWork.Products.ExistsAsync(productId, cancellationToken);
        if (!exists)
            throw new NotFoundException(nameof(Product), productId);

        var items = await _unitOfWork.Items.GetAllByProductIdAsync(productId, cancellationToken);
        return _mapper.Map<IEnumerable<ItemDto>>(items);
    }

    public async Task<ItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id, cancellationToken);
        if (item == null)
            throw new NotFoundException(nameof(Item), id);

        return _mapper.Map<ItemDto>(item);
    }

    public async Task<ItemDto> CreateAsync(CreateItemDto dto, CancellationToken cancellationToken = default)
    {
        var productExists = await _unitOfWork.Products.ExistsAsync(dto.ProductId, cancellationToken);
        if (!productExists)
            throw new NotFoundException(nameof(Product), dto.ProductId);

        var item = _mapper.Map<Item>(dto);
        await _unitOfWork.Items.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await _unitOfWork.Items.GetByIdAsync(item.Id, cancellationToken);
        return _mapper.Map<ItemDto>(created!);
    }

    public async Task<ItemDto> UpdateAsync(
        int id, UpdateItemDto dto, CancellationToken cancellationToken = default)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id, cancellationToken);
        if (item == null)
            throw new NotFoundException(nameof(Item), id);

        item.Quantity = dto.Quantity;
        await _unitOfWork.Items.UpdateAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _unitOfWork.Items.GetByIdAsync(id, cancellationToken);
        return _mapper.Map<ItemDto>(updated!);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id, cancellationToken);
        if (item == null)
            throw new NotFoundException(nameof(Item), id);

        await _unitOfWork.Items.DeleteAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
