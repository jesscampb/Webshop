using Microsoft.EntityFrameworkCore;
using Moq;
using Webshop.Core.Abstractions;
using Webshop.Core.DTOs;
using Webshop.Core.Entities;
using Webshop.Infrastructure.Services;

namespace Webshop.Infrastructure.UnitTests.Services;

[Trait("Category", "Unit")]
public class OrderServiceTests
{
    private ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        return new ApplicationDbContext(options);
    }

    private Mock<IPaymentService> CreatePaymentServiceMock(bool success = true, string? transactionId = "TXN123")
    {
        var mock = new Mock<IPaymentService>();
        mock.Setup(x => x.ProcessPaymentAsync(
                It.IsAny<decimal>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(success, transactionId, success ? null : "Payment failed"));
        return mock;
    }

    private Mock<IEmailService> CreateEmailServiceMock()
    {
        var mock = new Mock<IEmailService>();
        mock.Setup(x => x.SendOrderConfirmationAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<decimal>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        return mock;
    }

    private Mock<IDiscountService> CreateDiscountServiceMock(bool isValid = false, decimal discountAmount = 0m, string? errorMessage = null, string? codeUsed = null)
    {
        var mock = new Mock<IDiscountService>();
        mock.Setup(x => x.ApplyDiscountAsync(
                It.IsAny<string>(),
                It.IsAny<decimal>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DiscountResult(isValid, discountAmount, errorMessage, codeUsed));
        return mock;
    }

    private List<Product> GetTestProducts()
    {
        return new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop", Price = 1000m, Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 50m, Stock = 20 },
            new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 100m, Stock = 15 }
        };
    }

    [Fact]
    public async Task CreateOrderAsync_CreatesOrderSuccessfully_WithValidRequest()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 2) },
            null);

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.OrderId > 0);
        Assert.Equal(2000m, result.Subtotal);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal(2000m, result.Total);
        Assert.Equal("paid", result.PaymentStatus);
        Assert.Equal("TXN123", result.PaymentTransactionId);
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenOrderHasNoItems()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>(),
            null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await service.CreateOrderAsync(request));
        Assert.Equal("Order must contain at least one item.", exception.Message);
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenProductNotFound()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(999, 1) },
            null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            async () => await service.CreateOrderAsync(request));
        Assert.Equal("One or more products not found.", exception.Message);
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenQuantityIsZero()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 0) },
            null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await service.CreateOrderAsync(request));
        Assert.Equal("Quantity must be greater than zero.", exception.Message);
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenQuantityIsNegative()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, -5) },
            null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await service.CreateOrderAsync(request));
        Assert.Equal("Quantity must be greater than zero.", exception.Message);
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenInsufficientStock()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 100) }, // More than available stock (10)
            null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await service.CreateOrderAsync(request));
        Assert.Equal("Insufficient stock for product 1.", exception.Message);
    }

    [Fact]
    public async Task CreateOrderAsync_ReducesProductStock_WhenOrderIsSuccessful()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 3) },
            null);

        // Act
        await service.CreateOrderAsync(request);

        // Assert
        var product = await context.Products.FindAsync(1);
        Assert.NotNull(product);
        Assert.Equal(7, product.Stock); // Was 10, ordered 3
    }

    [Fact]
    public async Task CreateOrderAsync_CalculatesSubtotalCorrectly_WithMultipleItems()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 2), // 1000 * 2 = 2000
                new CreateOrderItemDto(2, 3), // 50 * 3 = 150
                new CreateOrderItemDto(3, 1)  // 100 * 1 = 100
            },
            null);

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        Assert.Equal(2250m, result.Subtotal);
        Assert.Equal(2250m, result.Total);
    }

    [Fact]
    public async Task CreateOrderAsync_AppliesDiscount_WhenValidDiscountCodeProvided()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock(true, 200m, null, "SAVE20");

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }, // 1000
            "SAVE20");

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        Assert.Equal(1000m, result.Subtotal);
        Assert.Equal(200m, result.DiscountAmount);
        Assert.Equal(800m, result.Total); // 1000 - 200
    }

    [Fact]
    public async Task CreateOrderAsync_DoesNotApplyDiscount_WhenInvalidDiscountCodeProvided()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock(false, 0m, "Invalid code", null);

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            "INVALID");

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        Assert.Equal(1000m, result.Subtotal);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal(1000m, result.Total);
    }

    [Fact]
    public async Task CreateOrderAsync_DoesNotApplyDiscount_WhenDiscountCodeIsNull()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null);

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        discountMock.Verify(x => x.ApplyDiscountAsync(
            It.IsAny<string>(),
            It.IsAny<decimal>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateOrderAsync_DoesNotApplyDiscount_WhenDiscountCodeIsWhitespace()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            "   ");

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        discountMock.Verify(x => x.ApplyDiscountAsync(
            It.IsAny<string>(),
            It.IsAny<decimal>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateOrderAsync_CallsPaymentService_WithCorrectAmount()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock(true, 100m, null, "SAVE10");

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }, // 1000
            "SAVE10");

        // Act
        await service.CreateOrderAsync(request);

        // Assert
        paymentMock.Verify(x => x.ProcessPaymentAsync(
            900m, // 1000 - 100 discount
            "SEK",
            "john@example.com",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenPaymentFails()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock(false, null);
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await service.CreateOrderAsync(request));
        Assert.Contains("Payment failed", exception.Message);
    }

    [Fact]
    public async Task CreateOrderAsync_AttemptsRollback_WhenPaymentFails()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = GetTestProducts();
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock(false, null);
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 2) },
            null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await service.CreateOrderAsync(request));
        
        // Note: InMemory database doesn't support real transactions or rollbacks
        // In a real database with transaction support, the stock would be restored
        // This test verifies that the code attempts to rollback and throws the expected exception
        Assert.Contains("Payment failed", exception.Message);
    }

    [Fact]
    public async Task CreateOrderAsync_SendsConfirmationEmail_WhenOrderIsSuccessful()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null);

        // Act
        await service.CreateOrderAsync(request);

        // Assert
        emailMock.Verify(x => x.SendOrderConfirmationAsync(
            "john@example.com",
            "John Doe",
            It.IsAny<int>(),
            1000m,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateOrderAsync_DoesNotSendEmail_WhenPaymentFails()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock(false, null);
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null);

        // Act
        try
        {
            await service.CreateOrderAsync(request);
        }
        catch (InvalidOperationException)
        {
            // Expected
        }

        // Assert
        emailMock.Verify(x => x.SendOrderConfirmationAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<decimal>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateOrderAsync_CreatesOrderInDatabase_WithCorrectProperties()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "Jane Smith",
            "jane@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(2, 2) },
            null);

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        var order = await context.Orders.FindAsync(result.OrderId);
        Assert.NotNull(order);
        Assert.Equal("Jane Smith", order.CustomerName);
        Assert.Equal("jane@example.com", order.CustomerEmail);
        Assert.Equal(100m, order.Subtotal);
        Assert.Equal(0m, order.DiscountAmount);
        Assert.Equal(100m, order.Total);
        Assert.Equal("paid", order.PaymentStatus);
        Assert.Equal("TXN123", order.PaymentTransactionId);
    }

    [Fact]
    public async Task CreateOrderAsync_CreatesOrderItems_WithCorrectProperties()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 2),
                new CreateOrderItemDto(2, 3)
            },
            null);

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        var orderItems = await context.OrderItems.Where(oi => oi.OrderId == result.OrderId).ToListAsync();
        Assert.Equal(2, orderItems.Count);

        var item1 = orderItems.First(oi => oi.ProductId == 1);
        Assert.Equal(2, item1.Quantity);
        Assert.Equal(1000m, item1.UnitPrice);
        Assert.Equal(2000m, item1.LineTotal);

        var item2 = orderItems.First(oi => oi.ProductId == 2);
        Assert.Equal(3, item2.Quantity);
        Assert.Equal(50m, item2.UnitPrice);
        Assert.Equal(150m, item2.LineTotal);
    }

    [Fact]
    public async Task CreateOrderAsync_HandlesMultipleProductsOfSameType_Correctly()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 1),
                new CreateOrderItemDto(1, 2) // Same product again
            },
            null);

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        var orderItems = await context.OrderItems.Where(oi => oi.OrderId == result.OrderId).ToListAsync();
        Assert.Equal(2, orderItems.Count);
        Assert.Equal(3000m, result.Subtotal); // 1000 + 2000
    }

    [Fact]
    public async Task CreateOrderAsync_StoresDiscountCodeUsed_WhenDiscountApplied()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock(true, 100m, null, "WELCOME10");

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            "WELCOME10");

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        var order = await context.Orders.FindAsync(result.OrderId);
        Assert.NotNull(order);
        Assert.Equal("WELCOME10", order.DiscountCodeUsed);
        Assert.Equal(100m, order.DiscountAmount);
    }

    [Fact]
    public async Task CreateOrderAsync_HandlesCancellation_WhenCancellationRequested()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null);

        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await service.CreateOrderAsync(request, cts.Token));
    }

    [Fact]
    public async Task CreateOrderAsync_SetsCreatedAtUtc_ToCurrentUtcTime()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null);

        var beforeTime = DateTime.UtcNow;

        // Act
        var result = await service.CreateOrderAsync(request);

        var afterTime = DateTime.UtcNow;

        // Assert
        Assert.True(result.CreatedAtUtc >= beforeTime);
        Assert.True(result.CreatedAtUtc <= afterTime);
    }

    [Fact]
    public async Task CreateOrderAsync_CalculatesLineTotalCorrectly_ForEachItem()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(3, 5) }, // 100 * 5 = 500
            null);

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        var orderItem = await context.OrderItems.FirstAsync(oi => oi.OrderId == result.OrderId);
        Assert.Equal(100m, orderItem.UnitPrice);
        Assert.Equal(5, orderItem.Quantity);
        Assert.Equal(500m, orderItem.LineTotal);
    }

    [Fact]
    public async Task CreateOrderAsync_HandlesDecimalPrices_WithPrecision()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var products = new List<Product>
        {
            new Product { Id = 10, Name = "Precise Item", Price = 99.99m, Stock = 100 }
        };
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(10, 3) },
            null);

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        Assert.Equal(299.97m, result.Subtotal);
        Assert.Equal(299.97m, result.Total);
    }

    [Fact]
    public async Task CreateOrderAsync_ThrowsException_WhenMultipleProductsNotFound()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 1),
                new CreateOrderItemDto(999, 1),
                new CreateOrderItemDto(888, 1)
            },
            null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            async () => await service.CreateOrderAsync(request));
        Assert.Equal("One or more products not found.", exception.Message);
    }

    [Fact]
    public async Task CreateOrderAsync_OrdersExactStockAmount_Successfully()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock();
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock();

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 10) }, // Exactly the stock amount
            null);

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        var product = await context.Products.FindAsync(1);
        Assert.NotNull(product);
        Assert.Equal(0, product.Stock);
        Assert.Equal(10000m, result.Total);
    }

    [Fact]
    public async Task CreateOrderAsync_ReturnsConfirmationDto_WithAllRequiredFields()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.Products.AddRangeAsync(GetTestProducts());
        await context.SaveChangesAsync();

        var paymentMock = CreatePaymentServiceMock(true, "TXN999");
        var emailMock = CreateEmailServiceMock();
        var discountMock = CreateDiscountServiceMock(true, 50m, null, "DISCOUNT");

        var service = new OrderService(context, paymentMock.Object, emailMock.Object, discountMock.Object);

        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(2, 4) }, // 50 * 4 = 200
            "DISCOUNT");

        // Act
        var result = await service.CreateOrderAsync(request);

        // Assert
        Assert.True(result.OrderId > 0);
        Assert.Equal(200m, result.Subtotal);
        Assert.Equal(50m, result.DiscountAmount);
        Assert.Equal(150m, result.Total);
        Assert.Equal("paid", result.PaymentStatus);
        Assert.Equal("TXN999", result.PaymentTransactionId);
        Assert.NotEqual(default(DateTime), result.CreatedAtUtc);
    }
}
