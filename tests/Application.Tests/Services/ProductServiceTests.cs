using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using ProductsAPI.Application.DTOs.Products;
using ProductsAPI.Application.Interfaces;
using ProductsAPI.Application.Mapping;
using ProductsAPI.Application.Services;
using ProductsAPI.Domain.Entities;
using ProductsAPI.Domain.Exceptions;
using Xunit;

namespace ProductsAPI.Application.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IProductRepository> _productRepoMock;
    private readonly Mock<IItemRepository> _itemRepoMock;
    private readonly IMapper _mapper;
    private readonly Mock<ILogger<ProductService>> _loggerMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _productRepoMock = new Mock<IProductRepository>();
        _itemRepoMock = new Mock<IItemRepository>();
        _loggerMock = new Mock<ILogger<ProductService>>();

        _unitOfWorkMock.Setup(u => u.Products).Returns(_productRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.Items).Returns(_itemRepoMock.Object);

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _service = new ProductService(_unitOfWorkMock.Object, _mapper, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult()
    {
        var products = new List<Product>
        {
            new() { Id = 1, ProductName = "Product 1", CreatedBy = "u@test.com", CreatedOn = DateTime.UtcNow },
            new() { Id = 2, ProductName = "Product 2", CreatedBy = "u@test.com", CreatedOn = DateTime.UtcNow }
        };

        _productRepoMock.Setup(r => r.GetAllAsync(1, 10, default)).ReturnsAsync(products);
        _productRepoMock.Setup(r => r.GetCountAsync(default)).ReturnsAsync(2);

        var result = await _service.GetAllAsync(1, 10);

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsProduct()
    {
        var product = new Product
        {
            Id = 1, ProductName = "Test", CreatedBy = "u@test.com",
            CreatedOn = DateTime.UtcNow, Items = new List<Item>()
        };
        _productRepoMock.Setup(r => r.GetByIdWithItemsAsync(1, default)).ReturnsAsync(product);

        var result = await _service.GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.ProductName.Should().Be("Test");
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ThrowsNotFoundException()
    {
        _productRepoMock.Setup(r => r.GetByIdWithItemsAsync(999, default)).ReturnsAsync((Product?)null);

        var act = async () => await _service.GetByIdAsync(999);

        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*999*");
    }

    [Fact]
    public async Task CreateAsync_CreatesAndReturnsProduct()
    {
        var dto = new CreateProductDto { ProductName = "New Product" };
        var saved = new Product
        {
            Id = 1, ProductName = "New Product",
            CreatedBy = "u@test.com", CreatedOn = DateTime.UtcNow
        };

        _productRepoMock.Setup(r => r.AddAsync(It.IsAny<Product>(), default)).ReturnsAsync(saved);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _service.CreateAsync(dto, "u@test.com");

        result.Should().NotBeNull();
        result.ProductName.Should().Be("New Product");
        _productRepoMock.Verify(r => r.AddAsync(It.IsAny<Product>(), default), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenExists_UpdatesAndReturnsProduct()
    {
        var existing = new Product
        {
            Id = 1, ProductName = "Old", CreatedBy = "u@test.com", CreatedOn = DateTime.UtcNow
        };
        _productRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(existing);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _service.UpdateAsync(1, new UpdateProductDto { ProductName = "New" }, "m@test.com");

        result.ProductName.Should().Be("New");
        existing.ModifiedBy.Should().Be("m@test.com");
        existing.ModifiedOn.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateAsync_WhenNotFound_ThrowsNotFoundException()
    {
        _productRepoMock.Setup(r => r.GetByIdAsync(999, default)).ReturnsAsync((Product?)null);

        var act = async () => await _service.UpdateAsync(999, new UpdateProductDto { ProductName = "X" }, "u");

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_WhenExists_DeletesProduct()
    {
        var product = new Product { Id = 1, ProductName = "P", CreatedBy = "u", CreatedOn = DateTime.UtcNow };
        _productRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(product);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        await _service.DeleteAsync(1);

        _productRepoMock.Verify(r => r.DeleteAsync(product, default), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenNotFound_ThrowsNotFoundException()
    {
        _productRepoMock.Setup(r => r.GetByIdAsync(999, default)).ReturnsAsync((Product?)null);

        var act = async () => await _service.DeleteAsync(999);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
