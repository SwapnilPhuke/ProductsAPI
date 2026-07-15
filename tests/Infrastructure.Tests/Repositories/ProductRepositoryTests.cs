using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ProductsAPI.Domain.Entities;
using ProductsAPI.Infrastructure.Data;
using ProductsAPI.Infrastructure.Data.Repositories;
using Xunit;

namespace ProductsAPI.Infrastructure.Tests.Repositories;

public class ProductRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ProductRepository _repository;

    public ProductRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new ProductRepository(_context);
    }

    private Product MakeProduct(string name = "Product") => new()
    {
        ProductName = name,
        CreatedBy = "test@test.com",
        CreatedOn = DateTime.UtcNow
    };

    [Fact]
    public async Task AddAsync_ShouldPersistProduct()
    {
        var product = MakeProduct();
        await _repository.AddAsync(product);
        await _context.SaveChangesAsync();

        var found = await _context.Products.FindAsync(product.Id);
        found.Should().NotBeNull();
        found!.ProductName.Should().Be("Product");
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsProduct()
    {
        var product = MakeProduct("FindMe");
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(product.Id);

        result.Should().NotBeNull();
        result!.ProductName.Should().Be("FindMe");
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        var result = await _repository.GetByIdAsync(9999);
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPaged()
    {
        for (var i = 1; i <= 5; i++)
        {
            _context.Products.Add(MakeProduct($"P{i}"));
        }
        await _context.SaveChangesAsync();

        var page1 = await _repository.GetAllAsync(1, 3);
        var page2 = await _repository.GetAllAsync(2, 3);

        page1.Should().HaveCount(3);
        page2.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetCountAsync_ReturnsCorrectCount()
    {
        _context.Products.Add(MakeProduct("A"));
        _context.Products.Add(MakeProduct("B"));
        await _context.SaveChangesAsync();

        var count = await _repository.GetCountAsync();
        count.Should().Be(2);
    }

    [Fact]
    public async Task ExistsAsync_WhenExists_ReturnsTrue()
    {
        var product = MakeProduct();
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var exists = await _repository.ExistsAsync(product.Id);
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsAsync_WhenNotExists_ReturnsFalse()
    {
        var exists = await _repository.ExistsAsync(9999);
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAsync_RemovesProduct()
    {
        var product = MakeProduct();
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        // Detach to avoid tracking conflict
        _context.Entry(product).State = EntityState.Detached;
        var tracked = await _context.Products.FindAsync(product.Id);
        await _repository.DeleteAsync(tracked!);
        await _context.SaveChangesAsync();

        var found = await _context.Products.FindAsync(product.Id);
        found.Should().BeNull();
    }

    public void Dispose() => _context.Dispose();
}
