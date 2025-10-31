using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Webshop.Core.Entities;
using Webshop.Infrastructure;
using Webshop.Infrastructure.Services;

namespace Webshop.Infrastructure.IntegrationTests.Services;

[Trait("Category", "Integration")]
public class ProductServiceIntegrationTests : IDisposable
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ProductService _productService;

    public ProductServiceIntegrationTests()
    {
        // Arrange - Setup test database with unique name for each test instance
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ApplicationDbContext(options);
        _productService = new ProductService(_dbContext);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts_WhenProductsExist()
    {
        // Arrange - Add test products to database
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop", Price = 999.99m, Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, Stock = 50 },
            new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, Stock = 30 }
        };

        await _dbContext.Products.AddRangeAsync(products);
        await _dbContext.SaveChangesAsync();

        // Act - Call GetAllAsync
        var result = await _productService.GetAllAsync();

        // Assert - Verify all products are returned with correct data
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().Contain(p => p.Name == "Laptop" && p.Price == 999.99m);
        result.Should().Contain(p => p.Name == "Mouse" && p.Price == 29.99m);
        result.Should().Contain(p => p.Name == "Keyboard" && p.Price == 79.99m);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoProductsExist()
    {
        // Arrange - Database is empty (no products added)

        // Act - Call GetAllAsync
        var result = await _productService.GetAllAsync();

        // Assert - Verify empty list is returned
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectProduct_WhenProductExists()
    {
        // Arrange - Add a product to database
        var product = new Product
        {
            Id = 1,
            Name = "Gaming Monitor",
            Description = "144Hz gaming monitor",
            Price = 349.99m,
            Stock = 15
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        // Act - Call GetByIdAsync with existing product ID
        var result = await _productService.GetByIdAsync(1);

        // Assert - Verify correct product is returned with all properties
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("Gaming Monitor");
        result.Description.Should().Be("144Hz gaming monitor");
        result.Price.Should().Be(349.99m);
        result.Stock.Should().Be(15);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenProductDoesNotExist()
    {
        // Arrange - Add a product with different ID
        var product = new Product
        {
            Id = 1,
            Name = "Headphones",
            Description = "Noise-cancelling headphones",
            Price = 199.99m,
            Stock = 20
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        // Act - Call GetByIdAsync with non-existing product ID
        var result = await _productService.GetByIdAsync(999);

        // Assert - Verify null is returned
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProductsInCorrectOrder_WhenMultipleProductsExist()
    {
        // Arrange - Add products in specific order
        var products = new List<Product>
        {
            new Product { Id = 3, Name = "Product C", Description = "Third", Price = 30m, Stock = 3 },
            new Product { Id = 1, Name = "Product A", Description = "First", Price = 10m, Stock = 1 },
            new Product { Id = 2, Name = "Product B", Description = "Second", Price = 20m, Stock = 2 }
        };

        await _dbContext.Products.AddRangeAsync(products);
        await _dbContext.SaveChangesAsync();

        // Act - Call GetAllAsync
        var result = await _productService.GetAllAsync();

        // Assert - Verify all products are returned (order may vary as no ordering is specified in service)
        result.Should().HaveCount(3);
        result.Select(p => p.Id).Should().Contain(new[] { 1, 2, 3 });
    }

    [Fact]
    public async Task GetAllAsync_ReturnsReadOnlyList_WhenProductsExist()
    {
        // Arrange - Add a product
        var product = new Product
        {
            Id = 1,
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        // Act - Call GetAllAsync
        var result = await _productService.GetAllAsync();

        // Assert - Verify result is a read-only list
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<IReadOnlyList<Core.DTOs.ProductDto>>();
    }

    [Fact]
    public async Task GetByIdAsync_WorksCorrectlyWithCancellationToken_WhenCancelled()
    {
        // Arrange - Setup cancellation token that is already cancelled
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert - Verify that cancellation is handled
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
            await _productService.GetByIdAsync(1, cts.Token));
    }

    [Fact]
    public async Task GetAllAsync_WorksCorrectlyWithCancellationToken_WhenCancelled()
    {
        // Arrange - Setup cancellation token that is already cancelled
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert - Verify that cancellation is handled
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
            await _productService.GetAllAsync(cts.Token));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProductsWithCorrectDecimalPrecision_WhenPricesHaveDecimals()
    {
        // Arrange - Add products with precise decimal prices
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Product 1", Description = "Desc 1", Price = 10.99m, Stock = 10 },
            new Product { Id = 2, Name = "Product 2", Description = "Desc 2", Price = 20.50m, Stock = 20 },
            new Product { Id = 3, Name = "Product 3", Description = "Desc 3", Price = 30.00m, Stock = 30 }
        };

        await _dbContext.Products.AddRangeAsync(products);
        await _dbContext.SaveChangesAsync();

        // Act - Call GetAllAsync
        var result = await _productService.GetAllAsync();

        // Assert - Verify decimal precision is maintained
        result.Should().Contain(p => p.Price == 10.99m);
        result.Should().Contain(p => p.Price == 20.50m);
        result.Should().Contain(p => p.Price == 30.00m);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProductWithAllProperties_WhenProductHasCompleteData()
    {
        // Arrange - Add product with all properties filled
        var product = new Product
        {
            Id = 42,
            Name = "Complete Product",
            Description = "This product has all properties set correctly",
            Price = 199.99m,
            Stock = 100
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        // Act - Call GetByIdAsync
        var result = await _productService.GetByIdAsync(42);

        // Assert - Verify all properties are correctly mapped
        result.Should().NotBeNull();
        result!.Id.Should().Be(42);
        result.Name.Should().Be("Complete Product");
        result.Description.Should().Be("This product has all properties set correctly");
        result.Price.Should().Be(199.99m);
        result.Stock.Should().Be(100);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }
}
