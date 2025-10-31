using System.Text.RegularExpressions;
using Webshop.Core.DTOs;

namespace Webshop.Core.Validation;

public class CreateOrderDtoValidator : IValidator<CreateOrderDto>
{
    private const int MaxCustomerNameLength = 100;
    private const int MinCustomerNameLength = 2;
    private const int MaxEmailLength = 256;
    private const int MaxItemsPerOrder = 50;

    public ValidationResult Validate(CreateOrderDto dto)
    {
        var result = new ValidationResult();

        if (dto == null)
        {
            result.AddError("Order data is required");
            return result;
        }

        ValidateCustomerName(dto.CustomerName, result);
        ValidateCustomerEmail(dto.CustomerEmail, result);
        ValidateItems(dto.Items, result);
        ValidateDiscountCode(dto.DiscountCode, result);

        return result;
    }

    private void ValidateCustomerName(string? name, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            result.AddError("Customer name is required");
            return;
        }

        if (name.Length < MinCustomerNameLength)
        {
            result.AddError($"Customer name must be at least {MinCustomerNameLength} characters");
        }

        if (name.Length > MaxCustomerNameLength)
        {
            result.AddError($"Customer name cannot exceed {MaxCustomerNameLength} characters");
        }

        if (name.Trim() != name)
        {
            result.AddError("Customer name cannot start or end with whitespace");
        }

        if (ContainsInvalidCharacters(name))
        {
            result.AddError("Customer name contains invalid characters");
        }

        if (IsAllNumbers(name))
        {
            result.AddError("Customer name cannot be only numbers");
        }
    }

    private void ValidateCustomerEmail(string? email, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            result.AddError("Customer email is required");
            return;
        }

        if (email.Length > MaxEmailLength)
        {
            result.AddError($"Email cannot exceed {MaxEmailLength} characters");
        }

        if (!IsValidEmail(email))
        {
            result.AddError("Invalid email format");
        }

        if (email.Contains(".."))
        {
            result.AddError("Email cannot contain consecutive dots");
        }

        if (email.StartsWith(".") || email.EndsWith("."))
        {
            result.AddError("Email cannot start or end with a dot");
        }
    }

    private void ValidateItems(IReadOnlyList<CreateOrderItemDto>? items, ValidationResult result)
    {
        if (items == null || items.Count == 0)
        {
            result.AddError("Order must contain at least one item");
            return;
        }

        if (items.Count > MaxItemsPerOrder)
        {
            result.AddError($"Order cannot contain more than {MaxItemsPerOrder} items");
        }

        for (int i = 0; i < items.Count; i++)
        {
            ValidateOrderItem(items[i], i, result);
        }

        // Check for duplicate product IDs
        var duplicates = items.GroupBy(x => x.ProductId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicates.Any())
        {
            result.AddError($"Duplicate product IDs found: {string.Join(", ", duplicates)}");
        }
    }

    private void ValidateOrderItem(CreateOrderItemDto item, int index, ValidationResult result)
    {
        if (item == null)
        {
            result.AddError($"Item at position {index} is null");
            return;
        }

        if (item.ProductId <= 0)
        {
            result.AddError($"Item at position {index} has invalid product ID: {item.ProductId}");
        }

        if (item.Quantity <= 0)
        {
            result.AddError($"Item at position {index} has invalid quantity: {item.Quantity}");
        }

        if (item.Quantity > 1000)
        {
            result.AddError($"Item at position {index} quantity exceeds maximum allowed (1000)");
        }
    }

    private void ValidateDiscountCode(string? code, ValidationResult result)
    {
        if (string.IsNullOrEmpty(code))
        {
            return; // Discount code is optional
        }

        if (code.Length > 50)
        {
            result.AddError("Discount code cannot exceed 50 characters");
        }

        if (code.Length < 3)
        {
            result.AddError("Discount code must be at least 3 characters");
        }

        if (!IsAlphanumeric(code))
        {
            result.AddError("Discount code can only contain letters and numbers");
        }

        if (code != code.ToUpperInvariant())
        {
            result.AddError("Discount code must be uppercase");
        }
    }

    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            // Simple but effective email regex
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
            return emailRegex.IsMatch(email);
        }
        catch
        {
            return false;
        }
    }

    private bool ContainsInvalidCharacters(string name)
    {
        // Allow letters, spaces, hyphens, apostrophes
        var validPattern = new Regex(@"^[a-zA-ZÀ-ÿ\s\-'\.]+$");
        return !validPattern.IsMatch(name);
    }

    private bool IsAllNumbers(string input)
    {
        return input.All(char.IsDigit);
    }

    private bool IsAlphanumeric(string input)
    {
        return input.All(char.IsLetterOrDigit);
    }
}
