namespace QuickBite.Api.Application.Services;

/// <summary>Manages ingredients referenced by product menu configurations.</summary>
public class IngredientService(IAppRepository repository) : IIngredientService
{
    /// <summary>Returns ingredients for administrators to manage.</summary>
    public Task<List<IngredientResponseDto>> GetAll(CancellationToken ct)
    {
        return repository.Query<Ingredient>()
            .OrderBy(ingredient => ingredient.Name)
            .Select(ingredient => ToResponse(ingredient))
            .ToListAsync(ct);
    }

    /// <summary>Creates an ingredient.</summary>
    public async Task<IngredientResponseDto> Create(IngredientDto dto, CancellationToken ct)
    {
        var name = dto.Name.Trim();
        var ingredient = new Ingredient { Name = name };
        await repository.AddAsync(ingredient, ct);
        await repository.SaveChangesAsync(ct);
        return ToResponse(ingredient);
    }

    /// <summary>Renames an ingredient and updates its active state.</summary>
    public async Task<IngredientResponseDto?> Update(Guid id, IngredientUpdateDto dto, CancellationToken ct)
    {
        var ingredient = await repository.Query<Ingredient>(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == id, ct);
        if (ingredient is null)
            return null;

        var name = dto.Name.Trim();
        ingredient.Name = name;
        ingredient.IsActive = dto.IsActive;
        await repository.SaveChangesAsync(ct);
        return ToResponse(ingredient);
    }

    /// <summary>Deactivates an ingredient while preserving past order details.</summary>
    public async Task<bool> Deactivate(Guid id, CancellationToken ct)
    {
        var ingredient = await repository.Query<Ingredient>(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == id, ct);
        if (ingredient is null)
            return false;

        ingredient.IsActive = false;
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static IngredientResponseDto ToResponse(Ingredient ingredient) =>
        new(ingredient.Id, ingredient.Name, ingredient.IsActive);
}
