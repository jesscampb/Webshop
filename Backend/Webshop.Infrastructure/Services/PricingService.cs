using Webshop.Core.Abstractions;
using Webshop.Core.Entities;

namespace Webshop.Infrastructure.Services;

public class PricingService : IPricingService
{
    private const decimal MaxPrice = 1000000m;
    private const decimal MinPrice = 0m;
    private const decimal SwedenTaxRate = 0.25m; // 25% VAT
    private const decimal FreeShippingThreshold = 500m; // SEK
    private const decimal StandardShippingCost = 49m; // SEK
    private const decimal ExpressShippingCost = 99m; // SEK
    private const decimal InternationalShippingBase = 149m; // SEK

    public decimal CalculateSubtotal(IEnumerable<OrderItem> items)
    {
        if (items == null || !items.Any())
        {
            return 0m;
        }

        decimal subtotal = 0m;

        foreach (var item in items)
        {
            if (item == null)
                continue;

            if (item.Quantity <= 0 || item.UnitPrice < 0)
                continue;

            var lineTotal = item.UnitPrice * item.Quantity;
            subtotal += lineTotal;
        }

        return RoundCurrency(subtotal);
    }

    public decimal CalculateTax(decimal amount, decimal taxRate)
    {
        if (amount < 0)
            return 0m;

        if (taxRate < 0 || taxRate > 1)
            throw new ArgumentException("Tax rate must be between 0 and 1", nameof(taxRate));

        var tax = amount * taxRate;
        return RoundCurrency(tax);
    }

    public decimal ApplyPercentageDiscount(decimal amount, decimal percentage, decimal? maxDiscount = null)
    {
        if (amount < 0)
            return 0m;

        if (percentage < 0)
            return 0m;

        if (percentage > 100)
            percentage = 100m;

        var discount = amount * (percentage / 100m);

        if (maxDiscount.HasValue && discount > maxDiscount.Value)
        {
            discount = maxDiscount.Value;
        }

        // Ensure discount doesn't exceed the amount
        if (discount > amount)
        {
            discount = amount;
        }

        return RoundCurrency(discount);
    }

    public decimal ApplyFixedDiscount(decimal amount, decimal discountAmount)
    {
        if (amount < 0)
            return 0m;

        if (discountAmount < 0)
            return 0m;

        // Discount cannot exceed the amount
        var actualDiscount = Math.Min(discountAmount, amount);
        
        return RoundCurrency(actualDiscount);
    }

    public decimal CalculateShipping(decimal subtotal, string country, bool expressShipping = false)
    {
        if (subtotal < 0)
            return 0m;

        if (string.IsNullOrWhiteSpace(country))
            country = "SE"; // Default to Sweden

        country = country.ToUpperInvariant();

        // Free shipping threshold check (Sweden only)
        if (country == "SE" && subtotal >= FreeShippingThreshold)
        {
            return 0m;
        }

        // Express shipping
        if (expressShipping)
        {
            return country == "SE" ? ExpressShippingCost : ExpressShippingCost + InternationalShippingBase;
        }

        // Standard shipping
        if (country == "SE")
        {
            return StandardShippingCost;
        }

        // International shipping
        return InternationalShippingBase;
    }

    public decimal RoundCurrency(decimal value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    public bool IsValidPrice(decimal price)
    {
        if (price < MinPrice || price > MaxPrice)
            return false;

        // Check that it has at most 2 decimal places
        var rounded = RoundCurrency(price);
        return rounded == price;
    }

    public decimal CalculateOrderTotal(decimal subtotal, decimal discount, decimal tax, decimal shipping)
    {
        if (subtotal < 0)
            subtotal = 0;

        if (discount < 0)
            discount = 0;

        if (discount > subtotal)
            discount = subtotal;

        if (tax < 0)
            tax = 0;

        if (shipping < 0)
            shipping = 0;

        var total = subtotal - discount + tax + shipping;

        // Total cannot be negative
        if (total < 0)
            total = 0;

        return RoundCurrency(total);
    }

    public bool QualifiesForFreeShipping(decimal subtotal, string country)
    {
        if (string.IsNullOrWhiteSpace(country))
            return false;

        country = country.ToUpperInvariant();

        // Only Sweden has free shipping threshold
        if (country != "SE")
            return false;

        return subtotal >= FreeShippingThreshold;
    }

    public decimal CalculateEffectiveDiscountRate(decimal originalAmount, decimal discountedAmount)
    {
        if (originalAmount <= 0)
            return 0m;

        if (discountedAmount < 0)
            discountedAmount = 0;

        if (discountedAmount > originalAmount)
            return 0m;

        var discount = originalAmount - discountedAmount;
        var rate = (discount / originalAmount) * 100m;

        return RoundCurrency(rate);
    }

    // Additional helper methods for more test scenarios

    public decimal CalculateVAT(decimal amountIncludingVAT)
    {
        // Calculate VAT from a price that includes VAT (Swedish 25%)
        var vatAmount = amountIncludingVAT - (amountIncludingVAT / (1 + SwedenTaxRate));
        return RoundCurrency(vatAmount);
    }

    public decimal RemoveVAT(decimal amountIncludingVAT)
    {
        var amountExcludingVAT = amountIncludingVAT / (1 + SwedenTaxRate);
        return RoundCurrency(amountExcludingVAT);
    }

    public decimal AddVAT(decimal amountExcludingVAT)
    {
        var amountIncludingVAT = amountExcludingVAT * (1 + SwedenTaxRate);
        return RoundCurrency(amountIncludingVAT);
    }

    public bool IsWholeAmount(decimal amount)
    {
        return amount == Math.Floor(amount);
    }

    public decimal CalculateBulkDiscount(decimal unitPrice, int quantity)
    {
        // Bulk discount rules:
        // 10+ items: 5% off
        // 50+ items: 10% off
        // 100+ items: 15% off
        
        decimal discountPercentage = 0m;

        if (quantity >= 100)
            discountPercentage = 15m;
        else if (quantity >= 50)
            discountPercentage = 10m;
        else if (quantity >= 10)
            discountPercentage = 5m;

        if (discountPercentage == 0)
            return 0m;

        var totalBeforeDiscount = unitPrice * quantity;
        return ApplyPercentageDiscount(totalBeforeDiscount, discountPercentage);
    }

    public decimal CalculateLoyaltyDiscount(decimal orderTotal, int customerOrderCount)
    {
        // Loyalty discount based on previous order count
        // 5+ orders: 5% off
        // 10+ orders: 10% off
        // 25+ orders: 15% off
        // 50+ orders: 20% off (capped)

        decimal discountPercentage = 0m;

        if (customerOrderCount >= 50)
            discountPercentage = 20m;
        else if (customerOrderCount >= 25)
            discountPercentage = 15m;
        else if (customerOrderCount >= 10)
            discountPercentage = 10m;
        else if (customerOrderCount >= 5)
            discountPercentage = 5m;

        if (discountPercentage == 0)
            return 0m;

        // Max loyalty discount is 500 SEK
        return ApplyPercentageDiscount(orderTotal, discountPercentage, maxDiscount: 500m);
    }
}
