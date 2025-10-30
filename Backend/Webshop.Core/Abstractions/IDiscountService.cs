namespace Webshop.Core.Abstractions;

public interface IDiscountService
{
    /// <summary>
    /// Validate and apply a discount code to a subtotal.
    /// </summary>
    Task<DiscountResult> ApplyDiscountAsync(string code, decimal subtotal, CancellationToken cancellationToken = default);
}

public record DiscountResult(bool IsValid, decimal DiscountAmount, string? ErrorMessage, string? CodeUsed);
