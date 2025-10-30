namespace Webshop.Core.Entities;

public class Order
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string? CustomerEmail { get; set; }
    public string? CustomerName { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public string? DiscountCodeUsed { get; set; }
    public string? PaymentTransactionId { get; set; }
    public string PaymentStatus { get; set; } = "pending"; // pending, paid, failed, refunded

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}


