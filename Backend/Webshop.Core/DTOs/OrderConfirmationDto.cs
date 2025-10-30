namespace Webshop.Core.DTOs;

public record OrderConfirmationDto(int OrderId, decimal Total, DateTime CreatedAtUtc);


