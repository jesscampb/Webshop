using Webshop.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace Webshop.Infrastructure.Services;

public class FakePaymentService : IPaymentService
{
    private readonly ILogger<FakePaymentService> _logger;

    public FakePaymentService(ILogger<FakePaymentService> logger)
    {
        _logger = logger;
    }

    public Task<PaymentResult> ProcessPaymentAsync(decimal amount, string currency, string customerEmail, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("FakePaymentService: Processing payment of {Amount} {Currency} for {Email}", amount, currency, customerEmail);

        // Simulate payment processing
        var transactionId = $"txn_{Guid.NewGuid():N}";
        
        // Fake failure for amounts over 100000 (for demo purposes)
        if (amount > 100000m)
        {
            _logger.LogWarning("FakePaymentService: Payment declined for amount {Amount}", amount);
            return Task.FromResult(new PaymentResult(false, null, "Payment declined: amount too large"));
        }

        _logger.LogInformation("FakePaymentService: Payment successful. Transaction ID: {TransactionId}", transactionId);
        return Task.FromResult(new PaymentResult(true, transactionId, null));
    }

    public Task<bool> RefundPaymentAsync(string transactionId, decimal amount, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("FakePaymentService: Refunding {Amount} for transaction {TransactionId}", amount, transactionId);
        
        // Simulate successful refund
        return Task.FromResult(true);
    }
}
