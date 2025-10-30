namespace Webshop.Core.Abstractions;

public interface IPaymentService
{
    /// <summary>
    /// Process a payment for an order.
    /// </summary>
    /// <returns>A payment transaction ID if successful.</returns>
    Task<PaymentResult> ProcessPaymentAsync(decimal amount, string currency, string customerEmail, CancellationToken cancellationToken = default);

    /// <summary>
    /// Refund a payment.
    /// </summary>
    Task<bool> RefundPaymentAsync(string transactionId, decimal amount, CancellationToken cancellationToken = default);
}

public record PaymentResult(bool Success, string? TransactionId, string? ErrorMessage);
