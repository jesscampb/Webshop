using Microsoft.EntityFrameworkCore;
using Webshop.Core.Abstractions;
using Webshop.Core.DTOs;
using Webshop.Core.Entities;

namespace Webshop.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _db;

    public OrderService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<OrderConfirmationDto> CreateOrderAsync(CreateOrderDto request, CancellationToken cancellationToken = default)
    {
        if (request.Items.Count == 0)
        {
            throw new InvalidOperationException("Order must contain at least one item.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToArray();
        var products = await _db.Products.Where(p => productIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, cancellationToken);

        if (products.Count != productIds.Length)
        {
            throw new KeyNotFoundException("One or more products not found.");
        }

        var order = new Order
        {
            CreatedAtUtc = DateTime.UtcNow,
            CustomerEmail = request.CustomerEmail,
            Total = 0m
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);

        var items = new List<OrderItem>(request.Items.Count);
        decimal total = 0m;

        foreach (var item in request.Items)
        {
            var product = products[item.ProductId];
            if (item.Quantity <= 0)
            {
                throw new InvalidOperationException("Quantity must be greater than zero.");
            }
            if (product.Stock < item.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for product {product.Id}.");
            }

            product.Stock -= item.Quantity;

            var unitPrice = product.Price;
            var lineTotal = unitPrice * item.Quantity;
            total += lineTotal;

            items.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = unitPrice,
                LineTotal = lineTotal
            });
        }

        await _db.OrderItems.AddRangeAsync(items, cancellationToken);
        order.Total = total;
        await _db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new OrderConfirmationDto(order.Id, order.Total, order.CreatedAtUtc);
    }
}


