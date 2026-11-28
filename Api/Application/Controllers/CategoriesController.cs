namespace QuickBite.Api.Application.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    /// <summary>Returns active categories. Admins can also see inactive categories.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var isAdmin = User.IsInRole("Admin");
        var categories = await categoryService.GetActive(isAdmin, cancellationToken);
        return Ok(categories);
    }

    /// <summary>Creates a category for the menu.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CategoryCreateDto request, CancellationToken cancellationToken)
    {
        var category = await categoryService.Create(request, cancellationToken);
        return Created($"api/categories/{category.Id}", category);
    }

    /// <summary>Updates a category.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, CategoryUpdateDto request, CancellationToken cancellationToken)
    {
        var category = await categoryService.Update(id, request, cancellationToken);
        if (category is null)
            return NotFound(new { message = "Kateqoriya tapılmadı." });

        return Ok(category);
    }

    /// <summary>Deactivates a category without deleting its products.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var deactivated = await categoryService.Deactivate(id, cancellationToken);
        if (!deactivated)
            return NotFound(new { message = "Kateqoriya tapılmadı." });

        return NoContent();
    }
}
