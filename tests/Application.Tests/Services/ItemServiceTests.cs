using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using ProductsAPI.Application.DTOs.Items;
using ProductsAPI.Application.Interfaces;
using ProductsAPI.Application.Mapping;
using ProductsAPI.Application.Services;
using ProductsAPI.Domain.Entities;
using ProductsAPI.Domain.Exceptions;
using Xunit;

namespace ProductsAPI.Application.Tests.Services;

public class ItemServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IProductRepository> _productRepoMock;
    private readonly Mock<IItemRepository> _itemRepoMock;
    private readonly IMapper _mapper;
    private readonly Mock<ILogger<ItemService>> _loggerMock;
    private readonly ItemService _service;

    public ItemServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _productRepoMock = new Mock<IProductRepository>();
        _itemRepoMock = new Mock<IItemRepository>();
        _loggerMock = new Mock<ILogger<ItemService>>();

        _unitOfWorkMock.Setup(u => u.Products).Returns(_productRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.Items).Returns(_itemRepoMock.Object);

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _service = new ItemService(_unitOfWorkMock.Object, _mapper, _loggerMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsItem()
    {
        var item = new Item { Id = 1, ProductId = 1, Quantity = 10, Product = new Product { ProductName = "P" } };
        _itemRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(item);

        var result = await _service.GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.Quantity.Should().Be(10);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ThrowsNotFoundException()
    {
        _itemRepoMock.Setup(r => r.GetByIdAsync(999, default)).ReturnsAsync((Item?)null);

        var act = async () => await _service.GetByIdAsync(999);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_WhenProductExists_CreatesItem()
    {
        var dto = new CreateItemDto { ProductId = 1, Quantity = 5 };
        var saved = new Item { Id = 0, ProductId = 1, Quantity = 5 }; // Id=0 since mock doesn't run EF
        var savedWithProduct = new Item { Id = 0, ProductId = 1, Quantity = 5, Product = new Product { ProductName = "P" } };

        _productRepoMock.Setup(r => r.ExistsAsync(1, default)).ReturnsAsync(true);
        _itemRepoMock.Setup(r => r.AddAsync(It.IsAny<Item>(), default)).ReturnsAsync(saved);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);
        _itemRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>(), default)).ReturnsAsync(savedWithProduct);

        var result = await _service.CreateAsync(dto);

        result.Should().NotBeNull();
        result.Quantity.Should().Be(5);
    }

    [Fact]
    public async Task CreateAsync_WhenProductNotFound_ThrowsNotFoundException()
    {
        _productRepoMock.Setup(r => r.ExistsAsync(999, default)).ReturnsAsync(false);

        var act = async () => await _service.CreateAsync(new CreateItemDto { ProductId = 999, Quantity = 1 });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_WhenExists_UpdatesQuantity()
    {
        var item = new Item { Id = 1, ProductId = 1, Quantity = 5, Product = new Product { ProductName = "P" } };
        var updatedItem = new Item { Id = 1, ProductId = 1, Quantity = 20, Product = new Product { ProductName = "P" } };

        _itemRepoMock.SetupSequence(r => r.GetByIdAsync(1, default))
            .ReturnsAsync(item)
            .ReturnsAsync(updatedItem);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _service.UpdateAsync(1, new UpdateItemDto { Quantity = 20 });

        result.Quantity.Should().Be(20);
    }

    [Fact]
    public async Task DeleteAsync_WhenExists_DeletesItem()
    {
        var item = new Item { Id = 1, ProductId = 1, Quantity = 5, Product = new Product { ProductName = "P" } };
        _itemRepoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(item);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        await _service.DeleteAsync(1);

        _itemRepoMock.Verify(r => r.DeleteAsync(item, default), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }
}
