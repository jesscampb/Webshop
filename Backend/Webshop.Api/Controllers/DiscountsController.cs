using Microsoft.AspNetCore.Mvc;
using Webshop.Core.Abstractions;

namespace Webshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiscountsController : ControllerBase
{
    private readonly IDiscountService _discountService;

    public DiscountsController(IDiscountService discountService)
    {
        _discountService = discountService;
    }

    [HttpPost("validate")]
    public async Task<IActionResult> ValidateCode(
        [FromQuery] string code, 
        [FromQuery] decimal subtotal,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return BadRequest(new { error = "Code is required" });
        }

        var result = await _discountService.ApplyDiscountAsync(code, subtotal, cancellationToken);
        
        if (!result.IsValid)
        {
            return BadRequest(new { error = result.ErrorMessage });
        }

        return Ok(new 
        { 
            valid = true,
            discountAmount = result.DiscountAmount,
            code = result.CodeUsed
        });
    }
}
