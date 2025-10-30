using Webshop.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace Webshop.Infrastructure.Services;

public class FakeEmailService : IEmailService
{
    private readonly ILogger<FakeEmailService> _logger;

    public FakeEmailService(ILogger<FakeEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendOrderConfirmationAsync(string toEmail, string customerName, int orderId, decimal total, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("FakeEmailService: Sending order confirmation to {Email}", toEmail);
        _logger.LogInformation("  Customer: {Name}, Order ID: {OrderId}, Total: {Total:C}", customerName, orderId, total);
        
        // Simulate email sending (in real app, would use SendGrid, SMTP, etc.)
        return Task.CompletedTask;
    }

    public Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("FakeEmailService: Sending email to {Email}", toEmail);
        _logger.LogInformation("  Subject: {Subject}", subject);
        _logger.LogInformation("  Body: {Body}", body);
        
        return Task.CompletedTask;
    }
}
