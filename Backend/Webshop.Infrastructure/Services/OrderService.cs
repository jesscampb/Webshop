using Microsoft.EntityFrameworkCore;
using Webshop.Core.Abstractions;
using Webshop.Core.DTOs;
using Webshop.Core.Entities;

namespace Webshop.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _db;
    private readonly IPaymentService _paymentService;
    private readonly IEmailService _emailService;
    private readonly IDiscountService _discountService;

    public OrderService(
        ApplicationDbContext db, 
        IPaymentService paymentService,
        IEmailService emailService,
        IDiscountService discountService)
    {
        _db = db;
        _paymentService = paymentService;
        _emailService = emailService;
        _discountService = discountService;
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
            CustomerName = request.CustomerName,
            Subtotal = 0m,
            DiscountAmount = 0m,
            Total = 0m,
            PaymentStatus = "pending"
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);

        var items = new List<OrderItem>(request.Items.Count);
        decimal subtotal = 0m;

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
            subtotal += lineTotal;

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
        order.Subtotal = subtotal;

        // Apply discount code if provided
        decimal discountAmount = 0m;
        if (!string.IsNullOrWhiteSpace(request.DiscountCode))
        {
            var discountResult = await _discountService.ApplyDiscountAsync(request.DiscountCode, subtotal, cancellationToken);
            if (discountResult.IsValid)
            {
                discountAmount = discountResult.DiscountAmount;
                order.DiscountCodeUsed = discountResult.CodeUsed;
                order.DiscountAmount = discountAmount;
            }
        }

        var total = subtotal - discountAmount;
        order.Total = total;

        // Process payment
        var paymentResult = await _paymentService.ProcessPaymentAsync(total, "SEK", request.CustomerEmail, cancellationToken);
        
        if (paymentResult.Success)
        {
            order.PaymentStatus = "paid";
            order.PaymentTransactionId = paymentResult.TransactionId;
        }
        else
        {
            order.PaymentStatus = "failed";
            await transaction.RollbackAsync(cancellationToken);
            throw new InvalidOperationException($"Payment failed: {paymentResult.ErrorMessage}");
        }

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        // Send confirmation email
        await _emailService.SendOrderConfirmationAsync(
            request.CustomerEmail, 
            request.CustomerName, 
            order.Id, 
            order.Total, 
            cancellationToken);

        return new OrderConfirmationDto(
            order.Id, 
            order.Subtotal,
            order.DiscountAmount,
            order.Total, 
            order.PaymentStatus,
            order.PaymentTransactionId,
            order.CreatedAtUtc);
    }
}


