namespace Webshop.Core.DTOs;

public record CreateOrderDto(string? CustomerEmail, IReadOnlyList<CreateOrderItemDto> Items);


