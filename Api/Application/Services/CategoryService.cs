namespace QuickBite.Api.Application.Services;

/// <summary>Contains category validation and persistence operations.</summary>
public class CategoryService(IAppRepository repository) : ICategoryService
{
    /// <summary>Returns categories for the public menu or all categories for an administrator.</summary>
    public Task<List<CategoryResponseDto>> GetActive(bool includeInactive, CancellationToken ct)
    {
        return repository.Query<Category>()
            .Where(category => includeInactive || category.IsActive)
            .OrderBy(category => category.Name)
            .Select(category => ToResponse(category))
            .ToListAsync(ct);
    }

    /// <summary>Creates a category.</summary>
    public async Task<CategoryResponseDto> Create(CategoryCreateDto dto, CancellationToken ct)
    {
        var name = dto.Name.Trim();
        var category = new Category { Name = name, Description = dto.Description.Trim() };
        await repository.AddAsync(category, ct);
        await repository.SaveChangesAsync(ct);
        return ToResponse(category);
    }

    /// <summary>Updates a category name, description, and active state.</summary>
    public async Task<CategoryResponseDto?> Update(Guid id, CategoryUpdateDto dto, CancellationToken ct)
    {
        var category = await repository.Query<Category>(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == id, ct);
        if (category is null)
            return null;

        var name = dto.Name.Trim();
        category.Name = name;
        category.Description = dto.Description.Trim();
        category.IsActive = dto.IsActive;
        await repository.SaveChangesAsync(ct);
        return ToResponse(category);
    }

    /// <summary>Deactivates a category without deleting product or order history.</summary>
    public async Task<bool> Deactivate(Guid id, CancellationToken ct)
    {
        var category = await repository.Query<Category>(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == id, ct);
        if (category is null)
            return false;

        category.IsActive = false;
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static CategoryResponseDto ToResponse(Category category) =>
        new(category.Id, category.Name, category.Description, category.IsActive);
}
