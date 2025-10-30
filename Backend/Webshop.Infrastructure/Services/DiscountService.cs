using Microsoft.EntityFrameworkCore;
using Webshop.Core.Abstractions;
using Webshop.Core.Entities;

namespace Webshop.Infrastructure.Services;

public class DiscountService : IDiscountService
{
    private readonly ApplicationDbContext _db;

    public DiscountService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<DiscountResult> ApplyDiscountAsync(string code, decimal subtotal, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return new DiscountResult(false, 0, "Discount code is required", null);
        }

        var discountCode = await _db.DiscountCodes
            .FirstOrDefaultAsync(dc => dc.Code == code.ToUpper(), cancellationToken);

        if (discountCode == null)
        {
            return new DiscountResult(false, 0, "Invalid discount code", null);
        }

        if (!discountCode.IsActive)
        {
            return new DiscountResult(false, 0, "Discount code is no longer active", null);
        }

        var now = DateTime.UtcNow;
        if (discountCode.ValidFrom.HasValue && now < discountCode.ValidFrom.Value)
        {
            return new DiscountResult(false, 0, "Discount code is not yet valid", null);
        }

        if (discountCode.ValidUntil.HasValue && now > discountCode.ValidUntil.Value)
        {
            return new DiscountResult(false, 0, "Discount code has expired", null);
        }

        if (discountCode.MaxUses.HasValue && discountCode.TimesUsed >= discountCode.MaxUses.Value)
        {
            return new DiscountResult(false, 0, "Discount code has reached maximum uses", null);
        }

        decimal discountAmount = 0;

        if (discountCode.DiscountPercent > 0)
        {
            discountAmount = subtotal * (discountCode.DiscountPercent / 100m);
        }
        else if (discountCode.DiscountFixedAmount.HasValue)
        {
            discountAmount = Math.Min(discountCode.DiscountFixedAmount.Value, subtotal);
        }

        // Increment usage count
        discountCode.TimesUsed++;
        await _db.SaveChangesAsync(cancellationToken);

        return new DiscountResult(true, discountAmount, null, discountCode.Code);
    }
}
