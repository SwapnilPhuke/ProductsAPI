using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsAPI.Application.DTOs.Common;
using ProductsAPI.Application.DTOs.Items;
using ProductsAPI.Application.Interfaces;

namespace ProductsAPI.API.Controllers.v1;

/// <summary>CRUD operations on Item resources.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
[Produces("application/json")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;
    private readonly ILogger<ItemsController> _logger;

    public ItemsController(IItemService itemService, ILogger<ItemsController> logger)
    {
        _itemService = itemService;
        _logger = logger;
    }

    /// <summary>Get a paginated list of all items.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<ItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize is < 1 or > 100) pageSize = 10;

        var result = await _itemService.GetAllAsync(pageNumber, pageSize, cancellationToken);
        return Ok(ApiResponseDto<PagedResultDto<ItemDto>>.SuccessResult(result));
    }

    /// <summary>Get all items belonging to a specific product.</summary>
    [HttpGet("by-product/{productId:int}")]
    [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<ItemDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByProductId(int productId, CancellationToken cancellationToken)
    {
        var result = await _itemService.GetByProductIdAsync(productId, cancellationToken);
        return Ok(ApiResponseDto<IEnumerable<ItemDto>>.SuccessResult(result));
    }

    /// <summary>Get a specific item by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponseDto<ItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _itemService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponseDto<ItemDto>.SuccessResult(result!));
    }

    /// <summary>Create a new item for a product.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,User")]
    [ProducesResponseType(typeof(ApiResponseDto<ItemDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateItemDto dto, CancellationToken cancellationToken)
    {
        var result = await _itemService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id, version = "1" },
            ApiResponseDto<ItemDto>.SuccessResult(result, "Item created successfully."));
    }

    /// <summary>Update an existing item's quantity.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,User")]
    [ProducesResponseType(typeof(ApiResponseDto<ItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(
        int id, [FromBody] UpdateItemDto dto, CancellationToken cancellationToken)
    {
        var result = await _itemService.UpdateAsync(id, dto, cancellationToken);
        return Ok(ApiResponseDto<ItemDto>.SuccessResult(result, "Item updated successfully."));
    }

    /// <summary>Delete an item (Admin only).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _itemService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponseDto<object>.SuccessResult(null!, "Item deleted successfully."));
    }
}
