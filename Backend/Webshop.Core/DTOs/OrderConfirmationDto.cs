namespace Webshop.Core.DTOs;

public record OrderConfirmationDto(
    int OrderId, 
    decimal Subtotal,
    decimal DiscountAmount,
    decimal Total, 
    string PaymentStatus,
    string? PaymentTransactionId,
    DateTime CreatedAtUtc);


