namespace Webshop.Core.Abstractions;

public interface IEmailService
{
    /// <summary>
    /// Send an order confirmation email.
    /// </summary>
    Task SendOrderConfirmationAsync(string toEmail, string customerName, int orderId, decimal total, CancellationToken cancellationToken = default);

    /// <summary>
    /// Send a generic notification email.
    /// </summary>
    Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default);
}
