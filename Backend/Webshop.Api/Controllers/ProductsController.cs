using Microsoft.AspNetCore.Mvc;
using Webshop.Core.Abstractions;

namespace Webshop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;

    public ProductsController(IProductService products)
    {
        _products = products;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        CancellationToken cancellationToken = default)
    {
        var items = await _products.GetAllAsync(cancellationToken);
        
        // Apply search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(p => 
                p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (p.Description != null && p.Description.Contains(search, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }

        // Apply price range filter
        if (minPrice.HasValue)
        {
            items = items.Where(p => p.Price >= minPrice.Value).ToList();
        }
        if (maxPrice.HasValue)
        {
            items = items.Where(p => p.Price <= maxPrice.Value).ToList();
        }

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await _products.GetByIdAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }
}


