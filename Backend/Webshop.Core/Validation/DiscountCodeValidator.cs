using Webshop.Core.Entities;

namespace Webshop.Core.Validation;

public class DiscountCodeValidator : IValidator<DiscountCode>
{
    private const int MaxCodeLength = 50;
    private const int MinCodeLength = 3;
    private const decimal MaxDiscountPercent = 100m;
    private const decimal MinDiscountPercent = 0.01m;
    private const decimal MaxDiscountFixed = 10000m;
    private const int MaxUses = 100000;

    public ValidationResult Validate(DiscountCode code)
    {
        var result = new ValidationResult();

        if (code == null)
        {
            result.AddError("Discount code is required");
            return result;
        }

        ValidateCode(code.Code, result);
        ValidateDiscountAmount(code.DiscountPercent, code.DiscountFixedAmount, result);
        ValidateDateRange(code.ValidFrom, code.ValidUntil, result);
        ValidateUsageLimits(code.MaxUses, code.TimesUsed, result);

        return result;
    }

    private void ValidateCode(string? code, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            result.AddError("Discount code value is required");
            return;
        }

        if (code.Length < MinCodeLength)
        {
            result.AddError($"Discount code must be at least {MinCodeLength} characters");
        }

        if (code.Length > MaxCodeLength)
        {
            result.AddError($"Discount code cannot exceed {MaxCodeLength} characters");
        }

        if (code != code.ToUpperInvariant())
        {
            result.AddError("Discount code must be uppercase");
        }

        if (!code.All(char.IsLetterOrDigit))
        {
            result.AddError("Discount code can only contain letters and numbers");
        }

        if (code.Contains(" "))
        {
            result.AddError("Discount code cannot contain spaces");
        }
    }

    private void ValidateDiscountAmount(decimal percent, decimal? fixedAmount, ValidationResult result)
    {
        bool hasPercent = percent > 0;
        bool hasFixed = fixedAmount.HasValue && fixedAmount.Value > 0;

        if (!hasPercent && !hasFixed)
        {
            result.AddError("Discount code must have either a percentage or fixed amount");
            return;
        }

        if (hasPercent && hasFixed)
        {
            result.AddError("Discount code cannot have both percentage and fixed amount");
        }

        if (hasPercent)
        {
            if (percent < MinDiscountPercent)
            {
                result.AddError($"Discount percentage must be at least {MinDiscountPercent}%");
            }

            if (percent > MaxDiscountPercent)
            {
                result.AddError($"Discount percentage cannot exceed {MaxDiscountPercent}%");
            }

            if (percent != Math.Round(percent, 2))
            {
                result.AddError("Discount percentage can only have up to 2 decimal places");
            }
        }

        if (hasFixed)
        {
            if (fixedAmount!.Value < MinDiscountPercent)
            {
                result.AddError($"Fixed discount must be at least {MinDiscountPercent:C}");
            }

            if (fixedAmount.Value > MaxDiscountFixed)
            {
                result.AddError($"Fixed discount cannot exceed {MaxDiscountFixed:C}");
            }

            if (fixedAmount.Value != Math.Round(fixedAmount.Value, 2))
            {
                result.AddError("Fixed discount can only have up to 2 decimal places");
            }
        }
    }

    private void ValidateDateRange(DateTime? validFrom, DateTime? validUntil, ValidationResult result)
    {
        if (validFrom.HasValue && validUntil.HasValue)
        {
            if (validFrom.Value >= validUntil.Value)
            {
                result.AddError("Valid from date must be before valid until date");
            }

            var duration = validUntil.Value - validFrom.Value;
            if (duration.TotalDays > 365)
            {
                result.AddError("Discount code validity period cannot exceed 365 days");
            }
        }

        if (validFrom.HasValue && validFrom.Value.Kind != DateTimeKind.Utc)
        {
            result.AddError("Valid from date must be in UTC");
        }

        if (validUntil.HasValue && validUntil.Value.Kind != DateTimeKind.Utc)
        {
            result.AddError("Valid until date must be in UTC");
        }
    }

    private void ValidateUsageLimits(int? maxUses, int timesUsed, ValidationResult result)
    {
        if (timesUsed < 0)
        {
            result.AddError("Times used cannot be negative");
        }

        if (maxUses.HasValue)
        {
            if (maxUses.Value <= 0)
            {
                result.AddError("Max uses must be greater than zero");
            }

            if (maxUses.Value > MaxUses)
            {
                result.AddError($"Max uses cannot exceed {MaxUses}");
            }

            if (timesUsed > maxUses.Value)
            {
                result.AddError("Times used cannot exceed max uses");
            }
        }
    }

    public bool IsActive(DiscountCode code)
    {
        if (code == null || !code.IsActive)
            return false;

        var now = DateTime.UtcNow;

        if (code.ValidFrom.HasValue && now < code.ValidFrom.Value)
            return false;

        if (code.ValidUntil.HasValue && now > code.ValidUntil.Value)
            return false;

        return true;
    }

    public bool IsWithinUsageLimit(DiscountCode code)
    {
        if (code == null)
            return false;

        if (!code.MaxUses.HasValue)
            return true;

        return code.TimesUsed < code.MaxUses.Value;
    }

    public bool CanBeUsed(DiscountCode code)
    {
        return IsActive(code) && IsWithinUsageLimit(code);
    }
}
