namespace QuickBite.Api.Application.Controllers;

[ApiController]
[Route("api/ingredients")]
[Authorize(Roles = "Admin")]
public class IngredientsController(IIngredientService ingredientService) : ControllerBase
{
    /// <summary>Returns the ingredients available for menu setup.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var ingredients = await ingredientService.GetAll(cancellationToken);
        return Ok(ingredients);
    }

    /// <summary>Creates an ingredient.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(IngredientDto request, CancellationToken cancellationToken)
    {
        var ingredient = await ingredientService.Create(request, cancellationToken);
        return Created($"api/ingredients/{ingredient.Id}", ingredient);
    }

    /// <summary>Updates an ingredient.</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, IngredientUpdateDto request, CancellationToken cancellationToken)
    {
        var ingredient = await ingredientService.Update(id, request, cancellationToken);
        if (ingredient is null)
            return NotFound(new { message = "Ingredient tapılmadı." });

        return Ok(ingredient);
    }

    /// <summary>Deactivates an ingredient without changing saved order snapshots.</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var deactivated = await ingredientService.Deactivate(id, cancellationToken);
        if (!deactivated)
            return NotFound(new { message = "Ingredient tapılmadı." });

        return NoContent();
    }
}
