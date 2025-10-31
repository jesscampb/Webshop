using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Webshop.Core.Abstractions;
using Webshop.Core.DTOs;
using Webshop.Core.Entities;
using Webshop.Infrastructure;
using Webshop.Infrastructure.Services;

namespace Webshop.Infrastructure.IntegrationTests.Services;

[Trait("Category", "Integration")]
public class OrderServiceIntegrationTests : IDisposable
{
    private readonly ApplicationDbContext _dbContext;
    private readonly Mock<IPaymentService> _mockPaymentService;
    private readonly Mock<IEmailService> _mockEmailService;
    private readonly Mock<IDiscountService> _mockDiscountService;
    private readonly OrderService _orderService;

    public OrderServiceIntegrationTests()
    {
        // Arrange - Setup test database with unique name for each test instance
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _dbContext = new ApplicationDbContext(options);
        
        // Setup mocks for external services
        _mockPaymentService = new Mock<IPaymentService>();
        _mockEmailService = new Mock<IEmailService>();
        _mockDiscountService = new Mock<IDiscountService>();
        
        _orderService = new OrderService(
            _dbContext, 
            _mockPaymentService.Object,
            _mockEmailService.Object,
            _mockDiscountService.Object);
    }

    [Fact]
    public async Task CreateOrderAsync_CreatesOrderSuccessfully_WhenValidRequestProvided()
    {
        // Arrange - Add products to database
        var product = new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Gaming laptop",
            Price = 1500m,
            Stock = 10
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        // Setup successful payment
        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN123", null));

        // Setup email service
        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 2)
            });

        // Act - Create order
        var result = await _orderService.CreateOrderAsync(request);

        // Assert - Verify order was created successfully
        result.Should().NotBeNull();
        result.Subtotal.Should().Be(3000m); // 2 * 1500
        result.DiscountAmount.Should().Be(0m);
        result.Total.Should().Be(3000m);
        result.PaymentStatus.Should().Be("paid");
        result.PaymentTransactionId.Should().Be("TXN123");

        // Verify order exists in database
        var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == result.OrderId);
        order.Should().NotBeNull();
        order!.CustomerName.Should().Be("John Doe");
        order.CustomerEmail.Should().Be("john@example.com");
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenOrderHasNoItems()
    {
        // Arrange - Create order with empty items list
        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>());

        // Act & Assert - Verify exception is thrown
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await _orderService.CreateOrderAsync(request));
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenProductNotFound()
    {
        // Arrange - Request product that doesn't exist
        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(999, 1)
            });

        // Act & Assert - Verify exception is thrown
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
            await _orderService.CreateOrderAsync(request));
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenQuantityIsZero()
    {
        // Arrange - Add product to database
        var product = new Product
        {
            Id = 1,
            Name = "Mouse",
            Description = "Wireless mouse",
            Price = 50m,
            Stock = 10
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 0)
            });

        // Act & Assert - Verify exception is thrown
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await _orderService.CreateOrderAsync(request));
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenQuantityIsNegative()
    {
        // Arrange - Add product to database
        var product = new Product
        {
            Id = 1,
            Name = "Keyboard",
            Description = "Mechanical keyboard",
            Price = 100m,
            Stock = 10
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, -1)
            });

        // Act & Assert - Verify exception is thrown
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await _orderService.CreateOrderAsync(request));
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenInsufficientStock()
    {
        // Arrange - Add product with limited stock
        var product = new Product
        {
            Id = 1,
            Name = "Monitor",
            Description = "4K Monitor",
            Price = 500m,
            Stock = 3
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 5)
            });

        // Act & Assert - Verify exception is thrown with correct message
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await _orderService.CreateOrderAsync(request));
        
        exception.Message.Should().Contain("Insufficient stock");
    }

    [Fact]
    public async Task CreateOrderAsync_ReducesProductStock_WhenOrderIsCreated()
    {
        // Arrange - Add product with initial stock
        var product = new Product
        {
            Id = 1,
            Name = "Headphones",
            Description = "Wireless headphones",
            Price = 150m,
            Stock = 20
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN456", null));

        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "Jane Smith",
            "jane@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 5)
            });

        // Act - Create order
        await _orderService.CreateOrderAsync(request);

        // Assert - Verify stock is reduced
        var updatedProduct = await _dbContext.Products.FindAsync(1);
        updatedProduct.Should().NotBeNull();
        updatedProduct!.Stock.Should().Be(15); // 20 - 5
    }

    [Fact]
    public async Task CreateOrderAsync_CreatesOrderWithMultipleItems_WhenMultipleProductsOrdered()
    {
        // Arrange - Add multiple products
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Product A", Description = "Desc A", Price = 100m, Stock = 10 },
            new Product { Id = 2, Name = "Product B", Description = "Desc B", Price = 200m, Stock = 10 },
            new Product { Id = 3, Name = "Product C", Description = "Desc C", Price = 300m, Stock = 10 }
        };

        await _dbContext.Products.AddRangeAsync(products);
        await _dbContext.SaveChangesAsync();

        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN789", null));

        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "Bob Johnson",
            "bob@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 2),
                new CreateOrderItemDto(2, 3),
                new CreateOrderItemDto(3, 1)
            });

        // Act - Create order
        var result = await _orderService.CreateOrderAsync(request);

        // Assert - Verify subtotal calculation
        result.Subtotal.Should().Be(1100m); // (2*100) + (3*200) + (1*300)
        
        // Verify order items in database
        var orderItems = await _dbContext.OrderItems.Where(oi => oi.OrderId == result.OrderId).ToListAsync();
        orderItems.Should().HaveCount(3);
    }

    [Fact]
    public async Task CreateOrderAsync_AppliesDiscount_WhenValidDiscountCodeProvided()
    {
        // Arrange - Add product
        var product = new Product
        {
            Id = 1,
            Name = "Tablet",
            Description = "Android tablet",
            Price = 300m,
            Stock = 5
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        // Setup discount service to return valid discount
        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync("SAVE20", 300m, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DiscountResult(true, 60m, null, "SAVE20"));

        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(240m, "SEK", "alice@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN111", null));

        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "Alice Wonder",
            "alice@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 1)
            },
            "SAVE20");

        // Act - Create order with discount
        var result = await _orderService.CreateOrderAsync(request);

        // Assert - Verify discount is applied
        result.Subtotal.Should().Be(300m);
        result.DiscountAmount.Should().Be(60m);
        result.Total.Should().Be(240m); // 300 - 60

        // Verify order in database has discount information
        var order = await _dbContext.Orders.FirstAsync(o => o.Id == result.OrderId);
        order.DiscountCodeUsed.Should().Be("SAVE20");
        order.DiscountAmount.Should().Be(60m);
    }

    [Fact]
    public async Task CreateOrderAsync_DoesNotApplyDiscount_WhenInvalidDiscountCodeProvided()
    {
        // Arrange - Add product
        var product = new Product
        {
            Id = 1,
            Name = "Camera",
            Description = "Digital camera",
            Price = 800m,
            Stock = 3
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        // Setup discount service to return invalid discount
        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync("INVALID", 800m, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DiscountResult(false, 0m, "Invalid discount code", null));

        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(800m, "SEK", "charlie@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN222", null));

        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "Charlie Brown",
            "charlie@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 1)
            },
            "INVALID");

        // Act - Create order with invalid discount
        var result = await _orderService.CreateOrderAsync(request);

        // Assert - Verify no discount is applied
        result.Subtotal.Should().Be(800m);
        result.DiscountAmount.Should().Be(0m);
        result.Total.Should().Be(800m);
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenPaymentFails()
    {
        // Arrange - Add product
        var product = new Product
        {
            Id = 1,
            Name = "Smartwatch",
            Description = "Fitness tracker",
            Price = 250m,
            Stock = 5
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        // Setup payment service to return failure
        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(false, null, "Card declined"));

        var request = new CreateOrderDto(
            "Dave Davis",
            "dave@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 2)
            });

        // Act & Assert - Verify exception is thrown with correct error message
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await _orderService.CreateOrderAsync(request));
        
        exception.Message.Should().Contain("Payment failed");
        exception.Message.Should().Contain("Card declined");
        
        // Note: Transaction rollback cannot be reliably tested with InMemory database
        // as it doesn't support real transactions. This would be tested with a real database.
    }

    [Fact]
    public async Task CreateOrderAsync_SendsConfirmationEmail_WhenOrderIsSuccessful()
    {
        // Arrange - Add product
        var product = new Product
        {
            Id = 1,
            Name = "Printer",
            Description = "Laser printer",
            Price = 400m,
            Stock = 2
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN333", null));

        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "Eve Evans",
            "eve@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 1)
            });

        // Act - Create order
        var result = await _orderService.CreateOrderAsync(request);

        // Assert - Verify email service was called
        _mockEmailService.Verify(
            x => x.SendOrderConfirmationAsync(
                "eve@example.com",
                "Eve Evans",
                result.OrderId,
                400m,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateOrderAsync_StoresCorrectOrderItemDetails_WhenOrderIsCreated()
    {
        // Arrange - Add product
        var product = new Product
        {
            Id = 1,
            Name = "Desk Lamp",
            Description = "LED desk lamp",
            Price = 45.99m,
            Stock = 15
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN444", null));

        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "Frank Foster",
            "frank@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 3)
            });

        // Act - Create order
        var result = await _orderService.CreateOrderAsync(request);

        // Assert - Verify order item details in database
        var orderItem = await _dbContext.OrderItems.FirstAsync(oi => oi.OrderId == result.OrderId);
        orderItem.ProductId.Should().Be(1);
        orderItem.Quantity.Should().Be(3);
        orderItem.UnitPrice.Should().Be(45.99m);
        orderItem.LineTotal.Should().Be(137.97m); // 3 * 45.99
    }

    [Fact]
    public async Task CreateOrderAsync_CreatesOrderWithCorrectTimestamp_WhenOrderIsCreated()
    {
        // Arrange - Add product
        var product = new Product
        {
            Id = 1,
            Name = "Mouse Pad",
            Description = "Gaming mouse pad",
            Price = 15m,
            Stock = 50
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN555", null));

        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "Grace Green",
            "grace@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 1)
            });

        var beforeCreate = DateTime.UtcNow;

        // Act - Create order
        var result = await _orderService.CreateOrderAsync(request);

        var afterCreate = DateTime.UtcNow;

        // Assert - Verify timestamp is reasonable
        result.CreatedAtUtc.Should().BeOnOrAfter(beforeCreate);
        result.CreatedAtUtc.Should().BeOnOrBefore(afterCreate);
    }

    [Fact]
    public async Task CreateOrderAsync_WorksCorrectlyWithCancellationToken_WhenCancelled()
    {
        // Arrange - Setup cancellation token that is already cancelled
        var cts = new CancellationTokenSource();
        cts.Cancel();

        var request = new CreateOrderDto(
            "Test User",
            "test@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 1)
            });

        // Act & Assert - Verify that cancellation is handled
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
            await _orderService.CreateOrderAsync(request, cts.Token));
    }

    [Fact]
    public async Task CreateOrderAsync_HandlesMultipleProductsWithDifferentPrices_WhenOrderIsCreated()
    {
        // Arrange - Add products with various prices
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Cheap Item", Description = "Budget", Price = 9.99m, Stock = 100 },
            new Product { Id = 2, Name = "Mid Item", Description = "Standard", Price = 99.99m, Stock = 50 },
            new Product { Id = 3, Name = "Expensive Item", Description = "Premium", Price = 999.99m, Stock = 10 }
        };

        await _dbContext.Products.AddRangeAsync(products);
        await _dbContext.SaveChangesAsync();

        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN666", null));

        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "Henry Hill",
            "henry@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 5),  // 5 * 9.99 = 49.95
                new CreateOrderItemDto(2, 2),  // 2 * 99.99 = 199.98
                new CreateOrderItemDto(3, 1)   // 1 * 999.99 = 999.99
            });

        // Act - Create order
        var result = await _orderService.CreateOrderAsync(request);

        // Assert - Verify correct total calculation
        result.Subtotal.Should().Be(1249.92m);
        result.Total.Should().Be(1249.92m);
    }

    [Fact]
    public async Task CreateOrderAsync_DoesNotReduceStockForOtherProducts_WhenOrderContainsSpecificProduct()
    {
        // Arrange - Add multiple products
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Ordered Product", Description = "Will be ordered", Price = 50m, Stock = 10 },
            new Product { Id = 2, Name = "Not Ordered", Description = "Won't be touched", Price = 100m, Stock = 20 }
        };

        await _dbContext.Products.AddRangeAsync(products);
        await _dbContext.SaveChangesAsync();

        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN777", null));

        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "Ivy Iris",
            "ivy@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 3)
            });

        // Act - Create order
        await _orderService.CreateOrderAsync(request);

        // Assert - Verify only ordered product's stock is reduced
        var orderedProduct = await _dbContext.Products.FindAsync(1);
        var notOrderedProduct = await _dbContext.Products.FindAsync(2);
        
        orderedProduct!.Stock.Should().Be(7); // 10 - 3
        notOrderedProduct!.Stock.Should().Be(20); // Unchanged
    }

    [Fact]
    public async Task CreateOrderAsync_CallsPaymentServiceWithCorrectParameters_WhenOrderIsCreated()
    {
        // Arrange - Add product
        var product = new Product
        {
            Id = 1,
            Name = "Test Product",
            Description = "For testing",
            Price = 123.45m,
            Stock = 5
        };

        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();

        _mockPaymentService
            .Setup(x => x.ProcessPaymentAsync(123.45m, "SEK", "test@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN888", null));

        _mockEmailService
            .Setup(x => x.SendOrderConfirmationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderDto(
            "Jack Jackson",
            "test@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 1)
            });

        // Act - Create order
        await _orderService.CreateOrderAsync(request);

        // Assert - Verify payment service was called with correct parameters
        _mockPaymentService.Verify(
            x => x.ProcessPaymentAsync(123.45m, "SEK", "test@example.com", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }
}
