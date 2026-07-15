using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsAPI.Application.DTOs.Common;
using ProductsAPI.Application.DTOs.Products;
using ProductsAPI.Application.Interfaces;

namespace ProductsAPI.API.Controllers.v1;

/// <summary>CRUD operations on Product resources.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductService productService,
        ICurrentUserService currentUserService,
        ILogger<ProductsController> logger)
    {
        _productService = productService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>Get a paginated list of all products.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize is < 1 or > 100) pageSize = 10;

        var result = await _productService.GetAllAsync(pageNumber, pageSize, cancellationToken);
        return Ok(ApiResponseDto<PagedResultDto<ProductDto>>.SuccessResult(result));
    }

    /// <summary>Get a specific product by ID (includes its items).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponseDto<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _productService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponseDto<ProductDto>.SuccessResult(result!));
    }

    /// <summary>Create a new product.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,User")]
    [ProducesResponseType(typeof(ApiResponseDto<ProductDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto, CancellationToken cancellationToken)
    {
        var createdBy = _currentUserService.Email ?? "system";
        var result = await _productService.CreateAsync(dto, createdBy, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id, version = "1" },
            ApiResponseDto<ProductDto>.SuccessResult(result, "Product created successfully."));
    }

    /// <summary>Update an existing product.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,User")]
    [ProducesResponseType(typeof(ApiResponseDto<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(
        int id, [FromBody] UpdateProductDto dto, CancellationToken cancellationToken)
    {
        var modifiedBy = _currentUserService.Email ?? "system";
        var result = await _productService.UpdateAsync(id, dto, modifiedBy, cancellationToken);
        return Ok(ApiResponseDto<ProductDto>.SuccessResult(result, "Product updated successfully."));
    }

    /// <summary>Delete a product (Admin only).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _productService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponseDto<object>.SuccessResult(null!, "Product deleted successfully."));
    }
}
