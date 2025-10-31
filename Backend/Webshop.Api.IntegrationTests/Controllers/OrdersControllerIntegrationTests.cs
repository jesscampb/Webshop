using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Webshop.Core.DTOs;
using Webshop.Core.Entities;
using Webshop.Infrastructure;

namespace Webshop.Api.IntegrationTests.Controllers;

[Trait("Category", "Integration")]
public class OrdersControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public OrdersControllerIntegrationTests(CustomWebApplicationFactory factory)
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
        // Clean up database after each test
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        db.Products.RemoveRange(db.Products);
        db.Orders.RemoveRange(db.Orders);
        db.OrderItems.RemoveRange(db.OrderItems);
        db.DiscountCodes.RemoveRange(db.DiscountCodes);
        db.SaveChanges();
        
        return Task.CompletedTask;
    }

    [Fact]
    public async Task CreateOrder_ReturnsCreated_WhenValidOrderWithSingleItem()
    {
        // Arrange - Seed a product
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "High-performance laptop",
            Price = 999.99m,
            Stock = 10
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 1)
            }
        );

        // Act - Call POST /api/orders
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify successful order creation
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<OrderConfirmationDto>();
        result.Should().NotBeNull();
        result!.OrderId.Should().BeGreaterThan(0);
        result.Subtotal.Should().Be(999.99m);
        result.DiscountAmount.Should().Be(0);
        result.Total.Should().Be(999.99m);
        result.PaymentStatus.Should().Be("paid");
        result.PaymentTransactionId.Should().NotBeNullOrEmpty();
        result.CreatedAtUtc.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));

        // Verify location header
        response.Headers.Location.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateOrder_ReturnsCreated_WhenValidOrderWithMultipleItems()
    {
        // Arrange - Seed multiple products
        await SeedProductsAsync(
            new Product { Id = 1, Name = "Laptop", Description = "Laptop", Price = 999.99m, Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Description = "Mouse", Price = 29.99m, Stock = 20 },
            new Product { Id = 3, Name = "Keyboard", Description = "Keyboard", Price = 79.99m, Stock = 15 }
        );

        var orderRequest = new CreateOrderDto(
            CustomerName: "Jane Smith",
            CustomerEmail: "jane.smith@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 2),
                new CreateOrderItemDto(ProductId: 2, Quantity: 3),
                new CreateOrderItemDto(ProductId: 3, Quantity: 1)
            }
        );

        // Act - Call POST /api/orders
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify successful order creation with correct totals
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<OrderConfirmationDto>();
        result.Should().NotBeNull();
        result!.OrderId.Should().BeGreaterThan(0);
        
        // Subtotal = (999.99 * 2) + (29.99 * 3) + (79.99 * 1) = 2169.94
        result.Subtotal.Should().Be(2169.94m);
        result.DiscountAmount.Should().Be(0m);
        result.Total.Should().Be(2169.94m);
        result.PaymentStatus.Should().Be("paid");
    }

    [Fact]
    public async Task CreateOrder_AcceptsEmptyCustomerName_WhenOtherDataIsValid()
    {
        // Arrange - Seed a product
        // Note: Current implementation doesn't validate customer name
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Laptop",
            Price = 999.99m,
            Stock = 10
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 1)
            }
        );

        // Act - Call POST /api/orders with empty customer name
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Order is created (no validation on customer name currently)
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task CreateOrder_AcceptsAnyEmailFormat_WhenOtherDataIsValid()
    {
        // Arrange - Seed a product
        // Note: Current implementation doesn't validate email format
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Laptop",
            Price = 999.99m,
            Stock = 10
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "invalid-email",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 1)
            }
        );

        // Act - Call POST /api/orders with invalid email format
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Order is created (no validation on email format currently)
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task CreateOrder_ReturnsBadRequest_WhenItemsListIsEmpty()
    {
        // Arrange - No products needed for this test
        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>()
        );

        // Act - Call POST /api/orders with empty items
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify bad request
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateOrder_ReturnsBadRequest_WhenProductDoesNotExist()
    {
        // Arrange - No products seeded
        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 999, Quantity: 1)
            }
        );

        // Act - Call POST /api/orders with non-existent product
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify bad request
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateOrder_ReturnsBadRequest_WhenQuantityIsZero()
    {
        // Arrange - Seed a product
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Laptop",
            Price = 999.99m,
            Stock = 10
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 0)
            }
        );

        // Act - Call POST /api/orders with zero quantity
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify bad request
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateOrder_ReturnsBadRequest_WhenQuantityIsNegative()
    {
        // Arrange - Seed a product
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Laptop",
            Price = 999.99m,
            Stock = 10
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: -5)
            }
        );

        // Act - Call POST /api/orders with negative quantity
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify bad request
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateOrder_ReturnsBadRequest_WhenInsufficientStock()
    {
        // Arrange - Seed a product with limited stock
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Laptop",
            Price = 999.99m,
            Stock = 5
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 10)
            }
        );

        // Act - Call POST /api/orders requesting more than available stock
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify bad request
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateOrder_ReducesProductStock_WhenOrderIsCreated()
    {
        // Arrange - Seed a product with known stock
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Laptop",
            Price = 999.99m,
            Stock = 10
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 3)
            }
        );

        // Act - Create order
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify stock was reduced
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var product = await db.Products.FindAsync(1);
        
        product.Should().NotBeNull();
        product!.Stock.Should().Be(7); // 10 - 3 = 7
    }

    [Fact]
    public async Task CreateOrder_AppliesDiscountCorrectly_WhenValidDiscountCodeProvided()
    {
        // Arrange - Seed product and discount code
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Laptop",
            Price = 100m,
            Stock = 10
        });

        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "SAVE20",
            DiscountPercent = 20m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(1),
            MaxUses = 100,
            TimesUsed = 0
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 1)
            },
            DiscountCode: "SAVE20"
        );

        // Act - Create order with discount
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify discount applied
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<OrderConfirmationDto>();
        result.Should().NotBeNull();
        result!.Subtotal.Should().Be(100m);
        result.DiscountAmount.Should().Be(20m);
        result.Total.Should().Be(80m);
    }

    [Fact]
    public async Task CreateOrder_IgnoresInvalidDiscountCode_WhenDiscountCodeIsInvalid()
    {
        // Arrange - Seed product only (no discount code)
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Laptop",
            Price = 100m,
            Stock = 10
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 1)
            },
            DiscountCode: "INVALID"
        );

        // Act - Create order with invalid discount
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Order created but no discount applied
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<OrderConfirmationDto>();
        result.Should().NotBeNull();
        result!.Subtotal.Should().Be(100m);
        result.DiscountAmount.Should().Be(0m);
        result.Total.Should().Be(100m);
    }

    [Fact]
    public async Task CreateOrder_IgnoresExpiredDiscountCode_WhenDiscountCodeIsExpired()
    {
        // Arrange - Seed product and expired discount code
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Laptop",
            Price = 100m,
            Stock = 10
        });

        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "EXPIRED",
            DiscountPercent = 20m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(-10),
            ValidUntil = DateTime.UtcNow.AddDays(-1), // Expired yesterday
            MaxUses = 100,
            TimesUsed = 0
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 1)
            },
            DiscountCode: "EXPIRED"
        );

        // Act - Create order with expired discount
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Order created but no discount applied
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<OrderConfirmationDto>();
        result.Should().NotBeNull();
        result!.DiscountAmount.Should().Be(0m);
    }

    [Fact]
    public async Task CreateOrder_StoresOrderInDatabase_WhenOrderIsSuccessful()
    {
        // Arrange - Seed products
        await SeedProductsAsync(
            new Product { Id = 1, Name = "Laptop", Description = "Laptop", Price = 999.99m, Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Description = "Mouse", Price = 29.99m, Stock = 20 }
        );

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 1),
                new CreateOrderItemDto(ProductId: 2, Quantity: 2)
            }
        );

        // Act - Create order
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify order is in database
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<OrderConfirmationDto>();
        
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var order = await db.Orders.FindAsync(result!.OrderId);
        
        order.Should().NotBeNull();
        order!.CustomerName.Should().Be("John Doe");
        order.CustomerEmail.Should().Be("john.doe@example.com");
        order.Subtotal.Should().Be(1059.97m); // 999.99 + (29.99 * 2)
        order.Total.Should().Be(1059.97m);
        order.PaymentStatus.Should().Be("paid");
        order.PaymentTransactionId.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateOrder_HandlesDiscountCodeCaseInsensitively()
    {
        // Arrange - Seed product and discount code
        await SeedProductsAsync(new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Laptop",
            Price = 100m,
            Stock = 10
        });

        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "SAVE20",
            DiscountPercent = 20m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(1),
            MaxUses = 100,
            TimesUsed = 0
        });

        var orderRequest = new CreateOrderDto(
            CustomerName: "John Doe",
            CustomerEmail: "john.doe@example.com",
            Items: new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(ProductId: 1, Quantity: 1)
            },
            DiscountCode: "save20" // Lowercase
        );

        // Act - Create order with lowercase discount code
        var response = await _client.PostAsJsonAsync("/api/orders", orderRequest);

        // Assert - Verify discount applied (case-insensitive)
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<OrderConfirmationDto>();
        result.Should().NotBeNull();
        result!.DiscountAmount.Should().Be(20m);
    }

    // Helper method to seed products
    private async Task SeedProductsAsync(params Product[] products)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        await db.Products.AddRangeAsync(products);
        await db.SaveChangesAsync();
    }

    // Helper method to seed discount codes
    private async Task SeedDiscountCodeAsync(DiscountCode discountCode)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        await db.DiscountCodes.AddAsync(discountCode);
        await db.SaveChangesAsync();
    }
}
