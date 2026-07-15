using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ProductsAPI.API.Controllers.v1;
using ProductsAPI.Application.DTOs.Common;
using ProductsAPI.Application.DTOs.Products;
using ProductsAPI.Application.Interfaces;
using ProductsAPI.Domain.Exceptions;
using Xunit;

namespace ProductsAPI.API.Tests.Controllers;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> _productServiceMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly Mock<ILogger<ProductsController>> _loggerMock;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _productServiceMock = new Mock<IProductService>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _loggerMock = new Mock<ILogger<ProductsController>>();

        _currentUserServiceMock.Setup(c => c.Email).Returns("test@test.com");

        _controller = new ProductsController(
            _productServiceMock.Object,
            _currentUserServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithPagedResult()
    {
        var paged = new PagedResultDto<ProductDto>
        {
            Items = new List<ProductDto> { new() { Id = 1, ProductName = "P1" } },
            TotalCount = 1, PageNumber = 1, PageSize = 10
        };
        _productServiceMock.Setup(s => s.GetAllAsync(1, 10, default)).ReturnsAsync(paged);

        var result = await _controller.GetAll(1, 10);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ApiResponseDto<PagedResultDto<ProductDto>>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetById_WhenExists_ReturnsOk()
    {
        var product = new ProductDto { Id = 1, ProductName = "Test" };
        _productServiceMock.Setup(s => s.GetByIdAsync(1, default)).ReturnsAsync(product);

        var result = await _controller.GetById(1, default);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ApiResponseDto<ProductDto>>().Subject;
        response.Data!.Id.Should().Be(1);
    }

    [Fact]
    public async Task Create_ReturnsCreated()
    {
        var dto = new CreateProductDto { ProductName = "New" };
        var created = new ProductDto { Id = 1, ProductName = "New" };
        _productServiceMock.Setup(s => s.CreateAsync(dto, "test@test.com", default)).ReturnsAsync(created);

        var result = await _controller.Create(dto, default);

        var createdAt = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var response = createdAt.Value.Should().BeOfType<ApiResponseDto<ProductDto>>().Subject;
        response.Success.Should().BeTrue();
        response.Data!.ProductName.Should().Be("New");
    }

    [Fact]
    public async Task Delete_ReturnsOk()
    {
        _productServiceMock.Setup(s => s.DeleteAsync(1, default)).Returns(Task.CompletedTask);

        var result = await _controller.Delete(1, default);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ApiResponseDto<object>>().Subject;
        response.Success.Should().BeTrue();
    }

    [Theory]
    [InlineData(0, 10, 1)]   // pageNumber below 1 clamped to 1
    [InlineData(1, 0, 10)]   // pageSize below 1 clamped to 10
    [InlineData(1, 200, 10)] // pageSize above 100 clamped to 10
    public async Task GetAll_ClampsInvalidPagingValues(int pageNumber, int pageSize, int expectedPageSize)
    {
        var paged = new PagedResultDto<ProductDto> { Items = Enumerable.Empty<ProductDto>(), TotalCount = 0 };
        _productServiceMock.Setup(s => s.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), default))
            .ReturnsAsync(paged);

        await _controller.GetAll(pageNumber, pageSize);

        _productServiceMock.Verify(s => s.GetAllAsync(
            It.Is<int>(p => p >= 1),
            It.Is<int>(s => s == expectedPageSize || s == 10),
            default), Times.Once);
    }
}
