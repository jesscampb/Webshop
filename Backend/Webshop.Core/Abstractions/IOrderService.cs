using Webshop.Core.DTOs;

namespace Webshop.Core.Abstractions;

public interface IOrderService
{
    Task<OrderConfirmationDto> CreateOrderAsync(CreateOrderDto request, CancellationToken cancellationToken = default);
}


