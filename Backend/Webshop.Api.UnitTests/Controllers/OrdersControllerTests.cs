using Microsoft.AspNetCore.Mvc;
using Moq;
using Webshop.Api.Controllers;
using Webshop.Core.Abstractions;
using Webshop.Core.DTOs;

namespace Webshop.Api.UnitTests.Controllers;

[Trait("Category", "Unit")]
public class OrdersControllerTests
{
    private readonly Mock<IOrderService> _mockOrderService;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _mockOrderService = new Mock<IOrderService>();
        _controller = new OrdersController(_mockOrderService.Object);
    }

    #region Create

    [Fact]
    public async Task Create_ReturnsCreatedAtActionResult_WithOrderConfirmation()
    {
        // Arrange
        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 2)
            },
            null
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 1,
            Subtotal: 200m,
            DiscountAmount: 0m,
            Total: 200m,
            PaymentStatus: "paid",
            PaymentTransactionId: "TXN123",
            CreatedAtUtc: DateTime.UtcNow
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(confirmation);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedConfirmation = Assert.IsType<OrderConfirmationDto>(createdResult.Value);
        Assert.Equal(1, returnedConfirmation.OrderId);
        Assert.Equal(200m, returnedConfirmation.Total);
    }

    [Fact]
    public async Task Create_ReturnsCorrectRouteValues()
    {
        // Arrange
        var request = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 42,
            Subtotal: 100m,
            DiscountAmount: 0m,
            Total: 100m,
            PaymentStatus: "paid",
            PaymentTransactionId: "TXN123",
            CreatedAtUtc: DateTime.UtcNow
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(confirmation);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Null(createdResult.ActionName);
        Assert.NotNull(createdResult.RouteValues);
        Assert.Equal(42, createdResult.RouteValues["id"]);
    }

    [Fact]
    public async Task Create_WithDiscountCode_ReturnsCorrectConfirmation()
    {
        // Arrange
        var request = new CreateOrderDto(
            "Jane Smith",
            "jane@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 2) },
            "SAVE10"
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 1,
            Subtotal: 200m,
            DiscountAmount: 20m,
            Total: 180m,
            PaymentStatus: "paid",
            PaymentTransactionId: "TXN123",
            CreatedAtUtc: DateTime.UtcNow
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(confirmation);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedConfirmation = Assert.IsType<OrderConfirmationDto>(createdResult.Value);
        Assert.Equal(20m, returnedConfirmation.DiscountAmount);
        Assert.Equal(180m, returnedConfirmation.Total);
    }

    [Fact]
    public async Task Create_WithMultipleItems_ReturnsCorrectConfirmation()
    {
        // Arrange
        var request = new CreateOrderDto(
            "Bob Johnson",
            "bob@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 2),
                new CreateOrderItemDto(2, 3),
                new CreateOrderItemDto(3, 1)
            },
            null
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 1,
            Subtotal: 500m,
            DiscountAmount: 0m,
            Total: 500m,
            PaymentStatus: "paid",
            PaymentTransactionId: "TXN123",
            CreatedAtUtc: DateTime.UtcNow
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(confirmation);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedConfirmation = Assert.IsType<OrderConfirmationDto>(createdResult.Value);
        Assert.Equal(500m, returnedConfirmation.Subtotal);
    }

    [Fact]
    public async Task Create_WithPendingPayment_ReturnsCorrectStatus()
    {
        // Arrange
        var request = new CreateOrderDto(
            "Alice Brown",
            "alice@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 1,
            Subtotal: 100m,
            DiscountAmount: 0m,
            Total: 100m,
            PaymentStatus: "pending",
            PaymentTransactionId: null,
            CreatedAtUtc: DateTime.UtcNow
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(confirmation);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedConfirmation = Assert.IsType<OrderConfirmationDto>(createdResult.Value);
        Assert.Equal("pending", returnedConfirmation.PaymentStatus);
        Assert.Null(returnedConfirmation.PaymentTransactionId);
    }

    [Fact]
    public async Task Create_WithFailedPayment_ReturnsFailedStatus()
    {
        // Arrange
        var request = new CreateOrderDto(
            "Charlie Wilson",
            "charlie@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1000) },
            null
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 1,
            Subtotal: 100000m,
            DiscountAmount: 0m,
            Total: 100000m,
            PaymentStatus: "failed",
            PaymentTransactionId: null,
            CreatedAtUtc: DateTime.UtcNow
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(confirmation);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedConfirmation = Assert.IsType<OrderConfirmationDto>(createdResult.Value);
        Assert.Equal("failed", returnedConfirmation.PaymentStatus);
    }

    [Fact]
    public async Task Create_CallsServiceOnce()
    {
        // Arrange
        var request = new CreateOrderDto(
            "Test User",
            "test@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 1,
            Subtotal: 100m,
            DiscountAmount: 0m,
            Total: 100m,
            PaymentStatus: "paid",
            PaymentTransactionId: "TXN123",
            CreatedAtUtc: DateTime.UtcNow
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(confirmation);

        // Act
        await _controller.Create(request, CancellationToken.None);

        // Assert
        _mockOrderService.Verify(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_PassesCancellationToken()
    {
        // Arrange
        var cancellationToken = new CancellationToken();
        var request = new CreateOrderDto(
            "Test User",
            "test@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 1,
            Subtotal: 100m,
            DiscountAmount: 0m,
            Total: 100m,
            PaymentStatus: "paid",
            PaymentTransactionId: "TXN123",
            CreatedAtUtc: DateTime.UtcNow
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, cancellationToken))
            .ReturnsAsync(confirmation);

        // Act
        await _controller.Create(request, cancellationToken);

        // Assert
        _mockOrderService.Verify(x => x.CreateOrderAsync(request, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task Create_WithZeroTotal_ReturnsCorrectConfirmation()
    {
        // Arrange
        var request = new CreateOrderDto(
            "Free User",
            "free@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            "FREESHIP"
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 1,
            Subtotal: 50m,
            DiscountAmount: 50m,
            Total: 0m,
            PaymentStatus: "paid",
            PaymentTransactionId: "TXN123",
            CreatedAtUtc: DateTime.UtcNow
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(confirmation);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedConfirmation = Assert.IsType<OrderConfirmationDto>(createdResult.Value);
        Assert.Equal(0m, returnedConfirmation.Total);
    }

    [Fact]
    public async Task Create_WithLargeOrder_ReturnsCorrectConfirmation()
    {
        // Arrange
        var request = new CreateOrderDto(
            "Big Spender",
            "bigspender@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 100) },
            null
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 1,
            Subtotal: 10000m,
            DiscountAmount: 0m,
            Total: 10000m,
            PaymentStatus: "paid",
            PaymentTransactionId: "TXN123",
            CreatedAtUtc: DateTime.UtcNow
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(confirmation);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedConfirmation = Assert.IsType<OrderConfirmationDto>(createdResult.Value);
        Assert.Equal(10000m, returnedConfirmation.Total);
    }

    [Fact]
    public async Task Create_PreservesCreatedAtTime()
    {
        // Arrange
        var createdAt = DateTime.UtcNow;
        var request = new CreateOrderDto(
            "Time Test",
            "time@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null
        );

        var confirmation = new OrderConfirmationDto(
            OrderId: 1,
            Subtotal: 100m,
            DiscountAmount: 0m,
            Total: 100m,
            PaymentStatus: "paid",
            PaymentTransactionId: "TXN123",
            CreatedAtUtc: createdAt
        );

        _mockOrderService
            .Setup(x => x.CreateOrderAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(confirmation);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedConfirmation = Assert.IsType<OrderConfirmationDto>(createdResult.Value);
        Assert.Equal(createdAt, returnedConfirmation.CreatedAtUtc);
    }

    #endregion
}
