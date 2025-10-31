using Microsoft.Extensions.Logging;
using Moq;
using Webshop.Infrastructure.Services;

namespace Webshop.Infrastructure.UnitTests.Services;

[Trait("Category", "Unit")]
public class FakePaymentServiceTests
{
    private Mock<ILogger<FakePaymentService>> CreateLoggerMock()
    {
        return new Mock<ILogger<FakePaymentService>>();
    }

    [Fact]
    public async Task ProcessPaymentAsync_ReturnsSuccess_WithValidAmount()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(1000m, "SEK", "test@example.com");

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.TransactionId);
        Assert.StartsWith("txn_", result.TransactionId);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ReturnsFailure_WhenAmountExceeds100000()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(100001m, "SEK", "test@example.com");

        // Assert
        Assert.False(result.Success);
        Assert.Null(result.TransactionId);
        Assert.Equal("Payment declined: amount too large", result.ErrorMessage);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ReturnsSuccess_WhenAmountIsExactly100000()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(100000m, "SEK", "test@example.com");

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.TransactionId);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public async Task ProcessPaymentAsync_GeneratesUniqueTransactionIds_ForMultipleCalls()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result1 = await service.ProcessPaymentAsync(100m, "SEK", "test1@example.com");
        var result2 = await service.ProcessPaymentAsync(200m, "SEK", "test2@example.com");
        var result3 = await service.ProcessPaymentAsync(300m, "SEK", "test3@example.com");

        // Assert
        Assert.NotEqual(result1.TransactionId, result2.TransactionId);
        Assert.NotEqual(result2.TransactionId, result3.TransactionId);
        Assert.NotEqual(result1.TransactionId, result3.TransactionId);
    }

    [Fact]
    public async Task ProcessPaymentAsync_HandlesZeroAmount_Successfully()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(0m, "SEK", "test@example.com");

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.TransactionId);
    }

    [Fact]
    public async Task ProcessPaymentAsync_HandlesSmallAmount_Successfully()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(0.01m, "SEK", "test@example.com");

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.TransactionId);
    }

    [Fact]
    public async Task ProcessPaymentAsync_HandlesNegativeAmount_Successfully()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(-100m, "SEK", "test@example.com");

        // Assert
        Assert.True(result.Success); // Fake service doesn't validate negative amounts
        Assert.NotNull(result.TransactionId);
    }

    [Fact]
    public async Task ProcessPaymentAsync_AcceptsDifferentCurrencies()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var resultSEK = await service.ProcessPaymentAsync(100m, "SEK", "test@example.com");
        var resultUSD = await service.ProcessPaymentAsync(100m, "USD", "test@example.com");
        var resultEUR = await service.ProcessPaymentAsync(100m, "EUR", "test@example.com");

        // Assert
        Assert.True(resultSEK.Success);
        Assert.True(resultUSD.Success);
        Assert.True(resultEUR.Success);
    }

    [Fact]
    public async Task ProcessPaymentAsync_AcceptsEmptyCustomerEmail()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(100m, "SEK", "");

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.TransactionId);
    }

    [Fact]
    public async Task ProcessPaymentAsync_AcceptsNullCustomerEmail()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(100m, "SEK", null!);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.TransactionId);
    }

    [Fact]
    public async Task ProcessPaymentAsync_LogsInformationMessage_OnProcessing()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        await service.ProcessPaymentAsync(1000m, "SEK", "test@example.com");

        // Assert - Verify logging occurred
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Processing payment")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task ProcessPaymentAsync_LogsSuccessMessage_WhenPaymentSucceeds()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        await service.ProcessPaymentAsync(1000m, "SEK", "test@example.com");

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Payment successful")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task ProcessPaymentAsync_LogsWarningMessage_WhenPaymentDeclined()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        await service.ProcessPaymentAsync(200000m, "SEK", "test@example.com");

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Payment declined")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task ProcessPaymentAsync_HandlesCancellation_WhenCancellationRequested()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        // Note: FakePaymentService doesn't actually use the cancellation token,
        // but this test documents the expected behavior
        var result = await service.ProcessPaymentAsync(100m, "SEK", "test@example.com", cts.Token);
        
        // The fake implementation still succeeds even with cancelled token
        Assert.True(result.Success);
    }

    [Fact]
    public async Task ProcessPaymentAsync_TransactionIdFormat_IsValid()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(100m, "SEK", "test@example.com");

        // Assert
        Assert.NotNull(result.TransactionId);
        Assert.Matches(@"^txn_[a-f0-9]{32}$", result.TransactionId); // GUID format without dashes
    }

    [Fact]
    public async Task ProcessPaymentAsync_HandlesVeryLargeValidAmount_Successfully()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(99999.99m, "SEK", "test@example.com");

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.TransactionId);
    }

    [Fact]
    public async Task ProcessPaymentAsync_FailsForJustAboveThreshold()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.ProcessPaymentAsync(100000.01m, "SEK", "test@example.com");

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Payment declined: amount too large", result.ErrorMessage);
    }

    #region RefundPaymentAsync Tests

    [Fact]
    public async Task RefundPaymentAsync_ReturnsTrue_WithValidInputs()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.RefundPaymentAsync("txn_12345", 100m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task RefundPaymentAsync_ReturnsTrue_WithZeroAmount()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.RefundPaymentAsync("txn_12345", 0m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task RefundPaymentAsync_ReturnsTrue_WithNegativeAmount()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.RefundPaymentAsync("txn_12345", -100m);

        // Assert
        Assert.True(result); // Fake service doesn't validate
    }

    [Fact]
    public async Task RefundPaymentAsync_ReturnsTrue_WithEmptyTransactionId()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.RefundPaymentAsync("", 100m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task RefundPaymentAsync_ReturnsTrue_WithNullTransactionId()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.RefundPaymentAsync(null!, 100m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task RefundPaymentAsync_LogsInformationMessage()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        await service.RefundPaymentAsync("txn_12345", 100m);

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Refunding")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task RefundPaymentAsync_HandlesCancellation_WhenCancellationRequested()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act
        var result = await service.RefundPaymentAsync("txn_12345", 100m, cts.Token);

        // Assert
        // Fake implementation still succeeds even with cancelled token
        Assert.True(result);
    }

    [Fact]
    public async Task RefundPaymentAsync_HandlesVeryLargeAmount()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var result = await service.RefundPaymentAsync("txn_12345", 999999.99m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task RefundPaymentAsync_WorksWithRealTransactionId()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // First process a payment to get a real transaction ID
        var paymentResult = await service.ProcessPaymentAsync(100m, "SEK", "test@example.com");

        // Act
        var refundResult = await service.RefundPaymentAsync(paymentResult.TransactionId!, 100m);

        // Assert
        Assert.True(refundResult);
    }

    [Fact]
    public async Task RefundPaymentAsync_CanRefundPartialAmount()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Process full payment
        var paymentResult = await service.ProcessPaymentAsync(1000m, "SEK", "test@example.com");

        // Act - Refund partial amount
        var refundResult = await service.RefundPaymentAsync(paymentResult.TransactionId!, 500m);

        // Assert
        Assert.True(refundResult);
    }

    [Fact]
    public async Task RefundPaymentAsync_CanRefundMoreThanOriginalAmount()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Process payment
        var paymentResult = await service.ProcessPaymentAsync(100m, "SEK", "test@example.com");

        // Act - Try to refund more than original
        var refundResult = await service.RefundPaymentAsync(paymentResult.TransactionId!, 200m);

        // Assert
        Assert.True(refundResult); // Fake service doesn't validate amount
    }

    #endregion

    #region Integration-Style Tests

    [Fact]
    public async Task ProcessAndRefund_WorksTogether_InSequence()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var paymentResult = await service.ProcessPaymentAsync(500m, "SEK", "test@example.com");
        var refundResult = await service.RefundPaymentAsync(paymentResult.TransactionId!, 500m);

        // Assert
        Assert.True(paymentResult.Success);
        Assert.True(refundResult);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ConsistentBehavior_AcrossMultipleCalls()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var results = new List<bool>();
        for (int i = 0; i < 10; i++)
        {
            var result = await service.ProcessPaymentAsync(100m, "SEK", $"test{i}@example.com");
            results.Add(result.Success);
        }

        // Assert
        Assert.All(results, success => Assert.True(success));
    }

    [Fact]
    public async Task ProcessPaymentAsync_FailureThreshold_ConsistentBehavior()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakePaymentService(loggerMock.Object);

        // Act
        var justBelow = await service.ProcessPaymentAsync(100000m, "SEK", "test@example.com");
        var justAbove = await service.ProcessPaymentAsync(100001m, "SEK", "test@example.com");
        var wayAbove = await service.ProcessPaymentAsync(999999m, "SEK", "test@example.com");

        // Assert
        Assert.True(justBelow.Success);
        Assert.False(justAbove.Success);
        Assert.False(wayAbove.Success);
    }

    #endregion
}
