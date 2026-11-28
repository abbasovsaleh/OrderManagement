namespace QuickBite.Api.Application.Services;

/// <summary>Validates menu products and their ingredient rules.</summary>
public class ProductService(IAppRepository repository) : IProductService
{
    /// <summary>Returns active products, optionally filtered by category.</summary>
    public Task<List<ProductResponseDto>> GetActive(Guid? categoryId, bool includeInactive, CancellationToken ct)
    {
        return repository.Query<Product>()
            .Where(product => (includeInactive || product.IsActive) &&
                (includeInactive || product.Category!.IsActive) &&
                (!categoryId.HasValue || product.CategoryId == categoryId))
            .OrderBy(product => product.Name)
            .Select(product => ToResponse(product))
            .ToListAsync(ct);
    }

    /// <summary>Returns a product with its ingredient customization options.</summary>
    public async Task<ProductDetailsResponseDto?> GetDetails(Guid id, bool includeInactive, CancellationToken ct)
    {
        var product = await repository.Query<Product>()
            .Include(item => item.Ingredients)
            .ThenInclude(itemIngredient => itemIngredient.Ingredient)
            .SingleOrDefaultAsync(item => item.Id == id &&
                (includeInactive || (item.IsActive && item.Category!.IsActive)), ct);

        if (product is null)
            return null;

        var ingredientOptions = product.Ingredients
            .Where(item => includeInactive || item.Ingredient!.IsActive)
            .Select(item => new ProductIngredientOptionDto(
                item.IngredientId,
                item.Ingredient!.Name,
                item.Price,
                item.IsDefault,
                item.IsRemovable,
                item.IsRequired))
            .ToList();

        return new ProductDetailsResponseDto(ToResponse(product), ingredientOptions);
    }

    /// <summary>Creates a product in an active category.</summary>
    public async Task<ProductResponseDto> Create(ProductCreateDto dto, CancellationToken ct)
    {
        var categoryExists = await repository.Query<Category>()
            .AnyAsync(category => category.Id == dto.CategoryId && category.IsActive, ct);
        if (!categoryExists)
            throw new InvalidOperationException("Aktiv kateqoriya tapılmadı.");

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            BasePrice = dto.BasePrice,
            CategoryId = dto.CategoryId
        };

        await repository.AddAsync(product, ct);
        await repository.SaveChangesAsync(ct);
        return ToResponse(product);
    }

    /// <summary>Updates product details after validating its category.</summary>
    public async Task<ProductResponseDto?> Update(Guid id, ProductUpdateDto dto, CancellationToken ct)
    {
        var product = await repository.Query<Product>(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == id, ct);
        if (product is null)
            return null;

        var categoryExists = await repository.Query<Category>()
            .AnyAsync(category => category.Id == dto.CategoryId, ct);
        if (!categoryExists)
            throw new InvalidOperationException("Kateqoriya tapılmadı.");

        product.Name = dto.Name.Trim();
        product.Description = dto.Description.Trim();
        product.BasePrice = dto.BasePrice;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;
        await repository.SaveChangesAsync(ct);
        return ToResponse(product);
    }

    /// <summary>Replaces product ingredient options after validating all ingredients and prices.</summary>
    public async Task<bool> SetIngredients(Guid id, List<ProductIngredientDto> dto, CancellationToken ct)
    {
        var productExists = await repository.Query<Product>().AnyAsync(item => item.Id == id, ct);
        if (!productExists)
            return false;

        if (dto.Any(item => item.Price < 0) ||
            dto.Select(item => item.IngredientId).Distinct().Count() != dto.Count)
            throw new InvalidOperationException("Qiymət mənfi ola bilməz və ingredient təkrarlanmamalıdır.");

        var ingredientIds = dto.Select(item => item.IngredientId).ToList();
        var activeIngredientCount = await repository.Query<Ingredient>()
            .CountAsync(ingredient => ingredientIds.Contains(ingredient.Id) && ingredient.IsActive, ct);
        if (activeIngredientCount != ingredientIds.Distinct().Count())
            throw new InvalidOperationException("Bütün ingredient-lər mövcud və aktiv olmalıdır.");

        if (dto.Any(item => item.IsRequired && (!item.IsDefault || item.IsRemovable)))
            throw new InvalidOperationException("Required ingredient standart tərkibdə olmalı və çıxarıla bilməməlidir.");

        var existingOptions = await repository.Query<ProductIngredient>(tracking: true)
            .Where(item => item.ProductId == id)
            .ToListAsync(ct);
        repository.RemoveRange(existingOptions);

        foreach (var item in dto)
        {
            repository.Add(new ProductIngredient
            {
                ProductId = id,
                IngredientId = item.IngredientId,
                Price = item.Price,
                IsDefault = item.IsDefault,
                IsRemovable = item.IsRemovable,
                IsRequired = item.IsRequired
            });
        }

        await repository.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>Deactivates a product while retaining historical order snapshots.</summary>
    public async Task<bool> Deactivate(Guid id, CancellationToken ct)
    {
        var product = await repository.Query<Product>(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == id, ct);
        if (product is null)
            return false;

        product.IsActive = false;
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static ProductResponseDto ToResponse(Product product) =>
        new(product.Id, product.Name, product.Description, product.BasePrice, product.CategoryId, product.IsActive);
}
