using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Webshop.Core.DTOs;
using Webshop.Core.Entities;
using Webshop.Infrastructure;

namespace Webshop.Api.IntegrationTests.Controllers;

[Trait("Category", "Integration")]
public class ProductsControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public ProductsControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public Task InitializeAsync()
    {
        // Clear the database before each test
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Products.RemoveRange(db.Products);
        db.Orders.RemoveRange(db.Orders);
        db.OrderItems.RemoveRange(db.OrderItems);
        db.DiscountCodes.RemoveRange(db.DiscountCodes);
        db.SaveChanges();
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        // Clean up database after each test (InMemory database will be garbage collected)
        // Note: The factory is shared across all tests (IClassFixture), so we don't dispose it here
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        // Clear all data for good measure
        db.Products.RemoveRange(db.Products);
        db.Orders.RemoveRange(db.Orders);
        db.OrderItems.RemoveRange(db.OrderItems);
        db.DiscountCodes.RemoveRange(db.DiscountCodes);
        db.SaveChanges();
        
        return Task.CompletedTask;
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoProductsExist()
    {
        // Arrange - Database is empty (no products seeded in test setup)

        // Act - Call GET /api/products
        var response = await _client.GetAsync("/api/products");

        // Assert - Verify response is successful with empty list
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_ReturnsAllProducts_WhenProductsExist()
    {
        // Arrange - Seed database with products
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", Price = 1500m, Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 50m, Stock = 20 },
            new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 100m, Stock = 15 }
        });

        // Act - Call GET /api/products
        var response = await _client.GetAsync("/api/products");

        // Assert - Verify all products are returned
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(3);
        products.Should().Contain(p => p.Name == "Laptop");
        products.Should().Contain(p => p.Name == "Mouse");
        products.Should().Contain(p => p.Name == "Keyboard");
    }

    [Fact]
    public async Task GetAll_FiltersProductsBySearchTerm_WhenSearchParameterProvided()
    {
        // Arrange - Seed database with products
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Gaming Laptop", Description = "High-performance laptop", Price = 1500m, Stock = 10 },
            new Product { Id = 2, Name = "Office Laptop", Description = "Business laptop", Price = 1000m, Stock = 15 },
            new Product { Id = 3, Name = "Wireless Mouse", Description = "Ergonomic mouse", Price = 50m, Stock = 20 }
        });

        // Act - Call GET /api/products?search=laptop
        var response = await _client.GetAsync("/api/products?search=laptop");

        // Assert - Verify only laptops are returned
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(2);
        products.Should().Contain(p => p.Name == "Gaming Laptop");
        products.Should().Contain(p => p.Name == "Office Laptop");
        products.Should().NotContain(p => p.Name == "Wireless Mouse");
    }

    [Fact]
    public async Task GetAll_SearchIsCaseInsensitive_WhenSearchParameterProvided()
    {
        // Arrange - Seed database with products
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Gaming Keyboard", Description = "RGB keyboard", Price = 100m, Stock = 10 },
            new Product { Id = 2, Name = "Wireless Mouse", Description = "Bluetooth mouse", Price = 50m, Stock = 20 }
        });

        // Act - Call GET /api/products?search=GAMING (uppercase)
        var response = await _client.GetAsync("/api/products?search=GAMING");

        // Assert - Verify case-insensitive search works
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(1);
        products![0].Name.Should().Be("Gaming Keyboard");
    }

    [Fact]
    public async Task GetAll_SearchesInDescription_WhenSearchTermMatchesDescription()
    {
        // Arrange - Seed database with products
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Laptop", Description = "Perfect for gaming", Price = 1500m, Stock = 10 },
            new Product { Id = 2, Name = "Monitor", Description = "Office monitor", Price = 300m, Stock = 15 }
        });

        // Act - Call GET /api/products?search=gaming
        var response = await _client.GetAsync("/api/products?search=gaming");

        // Assert - Verify description search works
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(1);
        products![0].Name.Should().Be("Laptop");
    }

    [Fact]
    public async Task GetAll_FiltersProductsByMinPrice_WhenMinPriceParameterProvided()
    {
        // Arrange - Seed database with products of various prices
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Cheap Item", Description = "Budget", Price = 25m, Stock = 10 },
            new Product { Id = 2, Name = "Mid Item", Description = "Standard", Price = 100m, Stock = 15 },
            new Product { Id = 3, Name = "Expensive Item", Description = "Premium", Price = 500m, Stock = 5 }
        });

        // Act - Call GET /api/products?minPrice=100
        var response = await _client.GetAsync("/api/products?minPrice=100");

        // Assert - Verify only products with price >= 100 are returned
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(2);
        products.Should().Contain(p => p.Name == "Mid Item");
        products.Should().Contain(p => p.Name == "Expensive Item");
        products.Should().NotContain(p => p.Name == "Cheap Item");
    }

    [Fact]
    public async Task GetAll_FiltersProductsByMaxPrice_WhenMaxPriceParameterProvided()
    {
        // Arrange - Seed database with products of various prices
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Budget Mouse", Description = "Cheap", Price = 20m, Stock = 30 },
            new Product { Id = 2, Name = "Standard Mouse", Description = "Mid-range", Price = 50m, Stock = 20 },
            new Product { Id = 3, Name = "Premium Mouse", Description = "Expensive", Price = 150m, Stock = 10 }
        });

        // Act - Call GET /api/products?maxPrice=50
        var response = await _client.GetAsync("/api/products?maxPrice=50");

        // Assert - Verify only products with price <= 50 are returned
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(2);
        products.Should().Contain(p => p.Name == "Budget Mouse");
        products.Should().Contain(p => p.Name == "Standard Mouse");
        products.Should().NotContain(p => p.Name == "Premium Mouse");
    }

    [Fact]
    public async Task GetAll_FiltersProductsByPriceRange_WhenBothMinAndMaxPriceProvided()
    {
        // Arrange - Seed database with products of various prices
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Product A", Description = "Very Cheap", Price = 10m, Stock = 50 },
            new Product { Id = 2, Name = "Product B", Description = "Cheap", Price = 30m, Stock = 40 },
            new Product { Id = 3, Name = "Product C", Description = "Mid", Price = 75m, Stock = 30 },
            new Product { Id = 4, Name = "Product D", Description = "Expensive", Price = 150m, Stock = 20 },
            new Product { Id = 5, Name = "Product E", Description = "Very Expensive", Price = 500m, Stock = 10 }
        });

        // Act - Call GET /api/products?minPrice=30&maxPrice=150
        var response = await _client.GetAsync("/api/products?minPrice=30&maxPrice=150");

        // Assert - Verify only products within price range are returned
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(3);
        products.Should().Contain(p => p.Name == "Product B");
        products.Should().Contain(p => p.Name == "Product C");
        products.Should().Contain(p => p.Name == "Product D");
    }

    [Fact]
    public async Task GetAll_CombinesSearchAndPriceFilters_WhenMultipleParametersProvided()
    {
        // Arrange - Seed database with products
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Gaming Mouse", Description = "RGB", Price = 80m, Stock = 20 },
            new Product { Id = 2, Name = "Gaming Keyboard", Description = "Mechanical", Price = 120m, Stock = 15 },
            new Product { Id = 3, Name = "Office Mouse", Description = "Wireless", Price = 30m, Stock = 30 },
            new Product { Id = 4, Name = "Gaming Headset", Description = "Surround", Price = 150m, Stock = 10 }
        });

        // Act - Call GET /api/products?search=gaming&minPrice=80&maxPrice=130
        var response = await _client.GetAsync("/api/products?search=gaming&minPrice=80&maxPrice=130");

        // Assert - Verify combined filters work correctly
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(2);
        products.Should().Contain(p => p.Name == "Gaming Mouse");
        products.Should().Contain(p => p.Name == "Gaming Keyboard");
        products.Should().NotContain(p => p.Name == "Office Mouse"); // Doesn't match search
        products.Should().NotContain(p => p.Name == "Gaming Headset"); // Outside price range
    }

    [Fact]
    public async Task GetById_ReturnsProduct_WhenProductExists()
    {
        // Arrange - Seed database with a product
        await SeedProductsAsync(new[]
        {
            new Product { Id = 42, Name = "Test Product", Description = "Test Description", Price = 99.99m, Stock = 10 }
        });

        // Act - Call GET /api/products/42
        var response = await _client.GetAsync("/api/products/42");

        // Assert - Verify product is returned
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var product = await response.Content.ReadFromJsonAsync<ProductDto>();
        product.Should().NotBeNull();
        product!.Id.Should().Be(42);
        product.Name.Should().Be("Test Product");
        product.Description.Should().Be("Test Description");
        product.Price.Should().Be(99.99m);
        product.Stock.Should().Be(10);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenProductDoesNotExist()
    {
        // Arrange - Seed database with a different product
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Existing Product", Description = "Exists", Price = 50m, Stock = 5 }
        });

        // Act - Call GET /api/products/999 (non-existent)
        var response = await _client.GetAsync("/api/products/999");

        // Assert - Verify 404 Not Found is returned
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetById_ReturnsCorrectProduct_WhenMultipleProductsExist()
    {
        // Arrange - Seed database with multiple products
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Product 1", Description = "First", Price = 100m, Stock = 10 },
            new Product { Id = 2, Name = "Product 2", Description = "Second", Price = 200m, Stock = 20 },
            new Product { Id = 3, Name = "Product 3", Description = "Third", Price = 300m, Stock = 30 }
        });

        // Act - Call GET /api/products/2
        var response = await _client.GetAsync("/api/products/2");

        // Assert - Verify correct product is returned
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var product = await response.Content.ReadFromJsonAsync<ProductDto>();
        product.Should().NotBeNull();
        product!.Id.Should().Be(2);
        product.Name.Should().Be("Product 2");
        product.Description.Should().Be("Second");
    }

    [Fact]
    public async Task GetById_ReturnsProductWithAllProperties_WhenProductHasCompleteData()
    {
        // Arrange - Seed database with fully populated product
        await SeedProductsAsync(new[]
        {
            new Product 
            { 
                Id = 100, 
                Name = "Complete Product", 
                Description = "Has all properties filled", 
                Price = 249.99m, 
                Stock = 50 
            }
        });

        // Act - Call GET /api/products/100
        var response = await _client.GetAsync("/api/products/100");

        // Assert - Verify all properties are correctly serialized
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var product = await response.Content.ReadFromJsonAsync<ProductDto>();
        product.Should().NotBeNull();
        product!.Id.Should().Be(100);
        product.Name.Should().NotBeNullOrEmpty();
        product.Description.Should().NotBeNullOrEmpty();
        product.Price.Should().BeGreaterThan(0);
        product.Stock.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetAll_ReturnsOk_WhenNoFiltersMatch()
    {
        // Arrange - Seed database with products
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Mouse", Description = "Wireless", Price = 50m, Stock = 10 }
        });

        // Act - Call GET /api/products?search=keyboard (no matches)
        var response = await _client.GetAsync("/api/products?search=keyboard");

        // Assert - Verify empty list is returned (not 404)
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_HandlesSpecialCharactersInSearch_WhenSearchContainsSpecialChars()
    {
        // Arrange - Seed database with products
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "C# Programming Book", Description = "Learn C#", Price = 50m, Stock = 10 },
            new Product { Id = 2, Name = "Java Book", Description = "Learn Java", Price = 45m, Stock = 15 }
        });

        // Act - Call GET /api/products?search=C# (with special character)
        var response = await _client.GetAsync("/api/products?search=C%23"); // URL encoded #

        // Assert - Verify search handles special characters
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().HaveCount(1);
        products![0].Name.Should().Be("C# Programming Book");
    }

    [Fact]
    public async Task GetAll_ReturnsProductsWithDecimalPrices_WhenPricesHaveDecimals()
    {
        // Arrange - Seed database with products having decimal prices
        await SeedProductsAsync(new[]
        {
            new Product { Id = 1, Name = "Item 1", Description = "Test", Price = 19.99m, Stock = 10 },
            new Product { Id = 2, Name = "Item 2", Description = "Test", Price = 49.95m, Stock = 20 }
        });

        // Act - Call GET /api/products
        var response = await _client.GetAsync("/api/products");

        // Assert - Verify decimal prices are preserved
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products.Should().Contain(p => p.Price == 19.99m);
        products.Should().Contain(p => p.Price == 49.95m);
    }

    // Helper method to seed products into the database
    private async Task SeedProductsAsync(Product[] products)
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        dbContext.Products.AddRange(products);
        await dbContext.SaveChangesAsync();
    }
}
