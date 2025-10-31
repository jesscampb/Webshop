using Microsoft.AspNetCore.Mvc;
using Webshop.Core.Abstractions;
using Webshop.Core.DTOs;

namespace Webshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    [HttpPost]
    public async Task<ActionResult<OrderConfirmationDto>> Create([FromBody] CreateOrderDto request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _orders.CreateOrderAsync(request, cancellationToken);
            return CreatedAtAction(null, new { id = result.OrderId }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}


