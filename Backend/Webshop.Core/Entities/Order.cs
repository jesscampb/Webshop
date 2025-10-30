namespace Webshop.Core.Entities;

public class Order
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string? CustomerEmail { get; set; }
    public decimal Total { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}


