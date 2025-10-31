using Webshop.Core.Entities;

namespace Webshop.Core.Validation;

public class ProductValidator : IValidator<Product>
{
    private const int MaxNameLength = 200;
    private const int MinNameLength = 2;
    private const int MaxDescriptionLength = 2000;
    private const decimal MaxPrice = 1000000m;
    private const decimal MinPrice = 0.01m;
    private const int MaxStock = 100000;

    public ValidationResult Validate(Product product)
    {
        var result = new ValidationResult();

        if (product == null)
        {
            result.AddError("Product is required");
            return result;
        }

        ValidateName(product.Name, result);
        ValidateDescription(product.Description, result);
        ValidatePrice(product.Price, result);
        ValidateStock(product.Stock, result);

        return result;
    }

    private void ValidateName(string? name, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            result.AddError("Product name is required");
            return;
        }

        if (name.Length < MinNameLength)
        {
            result.AddError($"Product name must be at least {MinNameLength} characters");
        }

        if (name.Length > MaxNameLength)
        {
            result.AddError($"Product name cannot exceed {MaxNameLength} characters");
        }

        if (name.Trim() != name)
        {
            result.AddError("Product name cannot have leading or trailing whitespace");
        }
    }

    private void ValidateDescription(string? description, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            result.AddError("Product description is required");
            return;
        }

        if (description.Length > MaxDescriptionLength)
        {
            result.AddError($"Product description cannot exceed {MaxDescriptionLength} characters");
        }
    }

    private void ValidatePrice(decimal price, ValidationResult result)
    {
        if (price < MinPrice)
        {
            result.AddError($"Product price must be at least {MinPrice:C}");
        }

        if (price > MaxPrice)
        {
            result.AddError($"Product price cannot exceed {MaxPrice:C}");
        }

        if (price != Math.Round(price, 2))
        {
            result.AddError("Product price can only have up to 2 decimal places");
        }

        if (price < 0)
        {
            result.AddError("Product price cannot be negative");
        }
    }

    private void ValidateStock(int stock, ValidationResult result)
    {
        if (stock < 0)
        {
            result.AddError("Stock cannot be negative");
        }

        if (stock > MaxStock)
        {
            result.AddError($"Stock cannot exceed {MaxStock}");
        }
    }

    public bool IsValidPrice(decimal price)
    {
        return price >= MinPrice 
            && price <= MaxPrice 
            && price == Math.Round(price, 2);
    }

    public bool IsInStock(Product product)
    {
        return product != null && product.Stock > 0;
    }

    public bool HasSufficientStock(Product product, int requestedQuantity)
    {
        return product != null && product.Stock >= requestedQuantity;
    }
}
