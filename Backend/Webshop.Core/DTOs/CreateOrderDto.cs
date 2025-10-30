namespace Webshop.Core.DTOs;

public record CreateOrderDto(
    string CustomerName, 
    string CustomerEmail, 
    IReadOnlyList<CreateOrderItemDto> Items,
    string? DiscountCode = null);


