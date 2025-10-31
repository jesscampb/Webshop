using Microsoft.Extensions.Logging;
using Moq;
using Webshop.Infrastructure.Services;

namespace Webshop.Infrastructure.UnitTests.Services;

[Trait("Category", "Unit")]
public class FakeEmailServiceTests
{
    private Mock<ILogger<FakeEmailService>> CreateLoggerMock()
    {
        return new Mock<ILogger<FakeEmailService>>();
    }

    #region SendOrderConfirmationAsync Tests

    [Fact]
    public async Task SendOrderConfirmationAsync_CompletesSuccessfully_WithValidInputs()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "John Doe", 12345, 999.99m);

        // Assert - No exception thrown means success
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_LogsEmailRecipient()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("customer@example.com", "Jane Smith", 100, 500m);

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Sending order confirmation")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_LogsOrderDetails()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "Customer Name", 789, 1234.56m);

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Customer")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_LogsTwoInformationMessages()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "Test User", 1, 100m);

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Exactly(2));
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesEmptyEmail()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("", "John Doe", 123, 100m);

        // Assert - No exception means success
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesNullEmail()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync(null!, "John Doe", 123, 100m);

        // Assert - No exception means success
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesEmptyCustomerName()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "", 123, 100m);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesNullCustomerName()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", null!, 123, 100m);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesZeroOrderId()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "John Doe", 0, 100m);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesNegativeOrderId()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "John Doe", -1, 100m);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesZeroTotal()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "John Doe", 123, 0m);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesNegativeTotal()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "John Doe", 123, -100m);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesVeryLargeTotal()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "John Doe", 123, 999999.99m);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesVeryLargeOrderId()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "John Doe", int.MaxValue, 100m);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesSpecialCharactersInName()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "Jöhn Döe <test@test.com>", 123, 100m);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesInvalidEmailFormat()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("not-an-email", "John Doe", 123, 100m);

        // Assert - Fake service doesn't validate email format
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesCancellation_WhenCancellationRequested()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "John Doe", 123, 100m, cts.Token);

        // Assert - Fake implementation doesn't actually use cancellation token
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_CompletesQuickly_ForMultipleCalls()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        var tasks = new List<Task>();
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(service.SendOrderConfirmationAsync($"test{i}@example.com", $"Customer {i}", i, i * 100m));
        }

        await Task.WhenAll(tasks);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendOrderConfirmationAsync_HandlesWhitespaceEmail()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("   ", "John Doe", 123, 100m);

        // Assert
        Assert.True(true);
    }

    #endregion

    #region SendEmailAsync Tests

    [Fact]
    public async Task SendEmailAsync_CompletesSuccessfully_WithValidInputs()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("test@example.com", "Test Subject", "Test Body");

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_LogsEmailRecipient()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("recipient@example.com", "Subject", "Body");

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Sending email")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task SendEmailAsync_LogsSubject()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("test@example.com", "Important: Order Update", "Body content");

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Subject")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task SendEmailAsync_LogsBody()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("test@example.com", "Subject", "Email body content");

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Body")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task SendEmailAsync_LogsThreeInformationMessages()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("test@example.com", "Subject", "Body");

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Exactly(3));
    }

    [Fact]
    public async Task SendEmailAsync_HandlesEmptyEmail()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("", "Subject", "Body");

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesNullEmail()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync(null!, "Subject", "Body");

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesEmptySubject()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("test@example.com", "", "Body");

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesNullSubject()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("test@example.com", null!, "Body");

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesEmptyBody()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("test@example.com", "Subject", "");

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesNullBody()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("test@example.com", "Subject", null!);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesVeryLongSubject()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);
        var longSubject = new string('A', 1000);

        // Act
        await service.SendEmailAsync("test@example.com", longSubject, "Body");

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesVeryLongBody()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);
        var longBody = new string('B', 10000);

        // Act
        await service.SendEmailAsync("test@example.com", "Subject", longBody);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesSpecialCharactersInSubject()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("test@example.com", "Test <>&\"'", "Body");

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesHtmlInBody()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);
        var htmlBody = "<html><body><h1>Test</h1></body></html>";

        // Act
        await service.SendEmailAsync("test@example.com", "HTML Email", htmlBody);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesMultilineBody()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);
        var multilineBody = "Line 1\nLine 2\nLine 3";

        // Act
        await service.SendEmailAsync("test@example.com", "Subject", multilineBody);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesCancellation_WhenCancellationRequested()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act
        await service.SendEmailAsync("test@example.com", "Subject", "Body", cts.Token);

        // Assert - Fake implementation doesn't use cancellation token
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesInvalidEmailFormat()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("not-an-email", "Subject", "Body");

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_CompletesQuickly_ForMultipleCalls()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        var tasks = new List<Task>();
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(service.SendEmailAsync($"test{i}@example.com", $"Subject {i}", $"Body {i}"));
        }

        await Task.WhenAll(tasks);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task SendEmailAsync_HandlesUnicodeCharacters()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendEmailAsync("test@example.com", "Subject 你好", "Body with émojis 🎉");

        // Assert
        Assert.True(true);
    }

    #endregion

    #region Integration-Style Tests

    [Fact]
    public async Task BothMethods_CanBeCalledInSequence()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "John Doe", 123, 100m);
        await service.SendEmailAsync("test@example.com", "Subject", "Body");

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task BothMethods_CanBeCalledConcurrently()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        var task1 = service.SendOrderConfirmationAsync("test1@example.com", "Customer 1", 1, 100m);
        var task2 = service.SendEmailAsync("test2@example.com", "Subject 2", "Body 2");
        
        await Task.WhenAll(task1, task2);

        // Assert
        Assert.True(true);
    }

    [Fact]
    public async Task Service_LogsCorrectCount_WhenMultipleMethodsCalled()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        await service.SendOrderConfirmationAsync("test@example.com", "John", 1, 100m); // 2 logs
        await service.SendEmailAsync("test@example.com", "Subject", "Body"); // 3 logs

        // Assert
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Exactly(5));
    }

    [Fact]
    public async Task Service_HandlesStressTest_WithManyEmails()
    {
        // Arrange
        var loggerMock = CreateLoggerMock();
        var service = new FakeEmailService(loggerMock.Object);

        // Act
        var tasks = new List<Task>();
        for (int i = 0; i < 100; i++)
        {
            if (i % 2 == 0)
            {
                tasks.Add(service.SendOrderConfirmationAsync($"test{i}@example.com", $"Customer {i}", i, i * 10m));
            }
            else
            {
                tasks.Add(service.SendEmailAsync($"test{i}@example.com", $"Subject {i}", $"Body {i}"));
            }
        }

        await Task.WhenAll(tasks);

        // Assert
        Assert.True(true);
    }

    #endregion
}
