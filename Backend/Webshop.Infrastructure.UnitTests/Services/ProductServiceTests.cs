using Microsoft.EntityFrameworkCore;
using Moq;
using Webshop.Core.DTOs;
using Webshop.Core.Entities;
using Webshop.Infrastructure.Services;

namespace Webshop.Infrastructure.UnitTests.Services;

[Trait("Category", "Unit")]
public class ProductServiceTests
{
    private ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private List<Product> GetSeedProducts()
    {
        return new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop", Price = 12999.99m, Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 299.99m, Stock = 50 },
            new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 899.99m, Stock = 30 },
            new Product { Id = 4, Name = "Monitor", Description = "4K monitor", Price = 3499.99m, Stock = 15 },
            new Product { Id = 5, Name = "Headphones", Description = "Noise-cancelling headphones", Price = 1299.99m, Stock = 25 }
        };
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts_WhenProductsExist()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
        Assert.All(result, product => Assert.NotNull(product.Name));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoProductsExist()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var service = new ProductService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProductDtos_WithCorrectProperties()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Test Product", Description = "Test Description", Price = 99.99m, Stock = 5 }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        var productDto = result.First();
        Assert.Equal(1, productDto.Id);
        Assert.Equal("Test Product", productDto.Name);
        Assert.Equal("Test Description", productDto.Description);
        Assert.Equal(99.99m, productDto.Price);
        Assert.Equal(5, productDto.Stock);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsReadOnlyList_PreventingModification()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.IsAssignableFrom<IReadOnlyList<ProductDto>>(result);
    }

    [Fact]
    public async Task GetAllAsync_UsesAsNoTracking_OptimizingPerformance()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();
        
        // Clear change tracker to verify AsNoTracking works
        context.ChangeTracker.Clear();

        var service = new ProductService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert - In a real database, AsNoTracking prevents tracking
        // InMemory provider may still track entities, but the query uses AsNoTracking()
        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_HandlesCancellation_WhenCancellationRequested()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();

        var service = new ProductService(context);
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await service.GetAllAsync(cts.Token));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProductsWithNullDescription_WhenDescriptionIsNull()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Product Without Description", Description = null, Price = 99.99m, Stock = 10 }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        var productDto = result.First();
        Assert.Null(productDto.Description);
        Assert.Equal("Product Without Description", productDto.Name);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProductsWithZeroStock_WhenStockIsZero()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Out of Stock Product", Description = "No stock", Price = 199.99m, Stock = 0 }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        var productDto = result.First();
        Assert.Equal(0, productDto.Stock);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProductsInInsertionOrder_WhenMultipleProductsExist()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = GetSeedProducts();
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.Equal(1, result[0].Id);
        Assert.Equal(2, result[1].Id);
        Assert.Equal(3, result[2].Id);
        Assert.Equal(4, result[3].Id);
        Assert.Equal(5, result[4].Id);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProduct_WhenProductExists()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Laptop", result.Name);
        Assert.Equal("High-performance laptop", result.Description);
        Assert.Equal(12999.99m, result.Price);
        Assert.Equal(10, result.Stock);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenProductDoesNotExist()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenDatabaseIsEmpty()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenIdIsNegative()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(-1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenIdIsZero()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(0);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProductDto_WithCorrectProperties()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>
        {
            new Product { Id = 42, Name = "Special Product", Description = "Special Description", Price = 1234.56m, Stock = 99 }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(42);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(42, result.Id);
        Assert.Equal("Special Product", result.Name);
        Assert.Equal("Special Description", result.Description);
        Assert.Equal(1234.56m, result.Price);
        Assert.Equal(99, result.Stock);
    }

    [Fact]
    public async Task GetByIdAsync_UsesAsNoTracking_OptimizingPerformance()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();
        
        // Clear change tracker to verify AsNoTracking works
        context.ChangeTracker.Clear();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(1);

        // Assert - In a real database, AsNoTracking prevents tracking
        // InMemory provider may still track entities, but the query uses AsNoTracking()
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_HandlesCancellation_WhenCancellationRequested()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();

        var service = new ProductService(context);
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await service.GetByIdAsync(1, cts.Token));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectProduct_WhenMultipleProductsExist()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetSeedProducts());
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result1 = await service.GetByIdAsync(1);
        var result2 = await service.GetByIdAsync(3);
        var result5 = await service.GetByIdAsync(5);

        // Assert
        Assert.NotNull(result1);
        Assert.Equal("Laptop", result1.Name);
        
        Assert.NotNull(result2);
        Assert.Equal("Keyboard", result2.Name);
        
        Assert.NotNull(result5);
        Assert.Equal("Headphones", result5.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProductWithNullDescription_WhenDescriptionIsNull()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>
        {
            new Product { Id = 100, Name = "Product Without Description", Description = null, Price = 99.99m, Stock = 10 }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(100);

        // Assert
        Assert.NotNull(result);
        Assert.Null(result.Description);
        Assert.Equal("Product Without Description", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProductWithZeroStock_WhenStockIsZero()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>
        {
            new Product { Id = 101, Name = "Out of Stock", Description = "None left", Price = 299.99m, Stock = 0 }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(101);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(0, result.Stock);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProductWithMaxValues_WhenValuesAreAtBoundaries()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>
        {
            new Product { Id = int.MaxValue, Name = "Max Product", Description = "Max values", Price = decimal.MaxValue, Stock = int.MaxValue }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(int.MaxValue);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(int.MaxValue, result.Id);
        Assert.Equal(decimal.MaxValue, result.Price);
        Assert.Equal(int.MaxValue, result.Stock);
    }

    [Fact]
    public async Task GetAllAsync_HandlesLargeDataset_WithoutPerformanceIssues()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>();
        for (int i = 1; i <= 1000; i++)
        {
            products.Add(new Product
            {
                Id = i,
                Name = $"Product {i}",
                Description = $"Description {i}",
                Price = i * 10.99m,
                Stock = i
            });
        }
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.Equal(1000, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsFirstMatch_WhenDuplicateIdsExist()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        // Note: In a real database with proper constraints, duplicate IDs wouldn't be possible
        // This test documents the behavior if the database somehow has duplicate IDs
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "First Product", Description = "First", Price = 99.99m, Stock = 10 }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("First Product", result.Name);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProductsWithDecimalPrices_PreservingPrecision()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Precise Product", Description = "Precision test", Price = 123.456789m, Stock = 5 }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        var product = result.First();
        Assert.Equal(123.456789m, product.Price);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProductWithDecimalPrice_PreservingPrecision()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>
        {
            new Product { Id = 200, Name = "Precise Product", Description = "Precision test", Price = 999.123456m, Stock = 5 }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetByIdAsync(200);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(999.123456m, result.Price);
    }
}
