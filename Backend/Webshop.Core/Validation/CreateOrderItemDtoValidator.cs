using Webshop.Core.DTOs;

namespace Webshop.Core.Validation;

public class CreateOrderItemDtoValidator : IValidator<CreateOrderItemDto>
{
    private const int MaxQuantity = 1000;
    private const int MinQuantity = 1;

    public ValidationResult Validate(CreateOrderItemDto dto)
    {
        var result = new ValidationResult();

        if (dto == null)
        {
            result.AddError("Order item is required");
            return result;
        }

        ValidateProductId(dto.ProductId, result);
        ValidateQuantity(dto.Quantity, result);

        return result;
    }

    private void ValidateProductId(int productId, ValidationResult result)
    {
        if (productId <= 0)
        {
            result.AddError("Product ID must be greater than zero");
        }

        if (productId > int.MaxValue - 1000)
        {
            result.AddError("Product ID is out of valid range");
        }
    }

    private void ValidateQuantity(int quantity, ValidationResult result)
    {
        if (quantity < MinQuantity)
        {
            result.AddError($"Quantity must be at least {MinQuantity}");
        }

        if (quantity > MaxQuantity)
        {
            result.AddError($"Quantity cannot exceed {MaxQuantity}");
        }
    }

    public bool IsValidQuantity(int quantity)
    {
        return quantity >= MinQuantity && quantity <= MaxQuantity;
    }

    public bool IsValidProductId(int productId)
    {
        return productId > 0 && productId <= int.MaxValue - 1000;
    }
}
