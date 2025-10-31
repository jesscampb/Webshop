using Webshop.Core.Entities;

namespace Webshop.Core.Abstractions;

public interface IPricingService
{
    /// <summary>
    /// Calculate the subtotal for a collection of order items.
    /// </summary>
    decimal CalculateSubtotal(IEnumerable<OrderItem> items);

    /// <summary>
    /// Calculate tax on a given amount.
    /// </summary>
    decimal CalculateTax(decimal amount, decimal taxRate);

    /// <summary>
    /// Apply a discount to an amount.
    /// </summary>
    decimal ApplyPercentageDiscount(decimal amount, decimal percentage, decimal? maxDiscount = null);

    /// <summary>
    /// Apply a fixed discount to an amount.
    /// </summary>
    decimal ApplyFixedDiscount(decimal amount, decimal discountAmount);

    /// <summary>
    /// Calculate shipping cost based on subtotal and destination.
    /// </summary>
    decimal CalculateShipping(decimal subtotal, string country, bool expressShipping = false);

    /// <summary>
    /// Round a decimal to 2 decimal places (standard currency rounding).
    /// </summary>
    decimal RoundCurrency(decimal value);

    /// <summary>
    /// Validate that a price is within acceptable bounds.
    /// </summary>
    bool IsValidPrice(decimal price);

    /// <summary>
    /// Calculate the final total including subtotal, discount, tax, and shipping.
    /// </summary>
    decimal CalculateOrderTotal(decimal subtotal, decimal discount, decimal tax, decimal shipping);

    /// <summary>
    /// Determine if a customer qualifies for free shipping.
    /// </summary>
    bool QualifiesForFreeShipping(decimal subtotal, string country);

    /// <summary>
    /// Calculate the effective discount rate as a percentage.
    /// </summary>
    decimal CalculateEffectiveDiscountRate(decimal originalAmount, decimal discountedAmount);
}
