namespace QuickBite.Api.Application.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(IProductService productService) : ControllerBase
{
    /// <summary>Returns active products, optionally filtered by category.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Guid? categoryId, CancellationToken cancellationToken)
    {
        var includeInactive = User.IsInRole("Admin");
        var products = await productService.GetActive(categoryId, includeInactive, cancellationToken);
        return Ok(products);
    }

    /// <summary>Returns a product and its ingredient choices.</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var includeInactive = User.IsInRole("Admin");
        var product = await productService.GetDetails(id, includeInactive, cancellationToken);
        if (product is null)
            return NotFound(new { message = "Məhsul tapılmadı." });

        return Ok(product);
    }

    /// <summary>Creates a product in a category.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateDto request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await productService.Create(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    /// <summary>Updates a product.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, ProductUpdateDto request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await productService.Update(id, request, cancellationToken);
            if (product is null)
                return NotFound(new { message = "Məhsul tapılmadı." });

            return Ok(product);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    /// <summary>Sets the allowed ingredient options for a product.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/ingredients")]
    public async Task<IActionResult> SetIngredients(Guid id, List<ProductIngredientDto> request, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await productService.SetIngredients(id, request, cancellationToken);
            if (!updated)
                return NotFound(new { message = "Məhsul tapılmadı." });

            return NoContent();
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    /// <summary>Deactivates a product and preserves its order history.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var deactivated = await productService.Deactivate(id, cancellationToken);
        if (!deactivated)
            return NotFound(new { message = "Məhsul tapılmadı." });

        return NoContent();
    }
}
