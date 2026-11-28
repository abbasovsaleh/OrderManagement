namespace QuickBite.Api.Application.DTOs;

public record ProductCreateDto(
    [Required, MaxLength(120)] string Name,
    [MaxLength(1000)] string Description,
    [Range(0.01, 999999)] decimal BasePrice,
    Guid CategoryId);

public record ProductUpdateDto(
    [Required, MaxLength(120)] string Name,
    [MaxLength(1000)] string Description,
    [Range(0.01, 999999)] decimal BasePrice,
    Guid CategoryId,
    bool IsActive);

public record ProductResponseDto(
    Guid Id,
    string Name,
    string Description,
    decimal BasePrice,
    Guid CategoryId,
    bool IsActive);

public record ProductIngredientDto(
    [Required] Guid IngredientId,
    [Range(typeof(decimal), "0", "999999")] decimal Price,
    bool IsDefault,
    bool IsRemovable,
    bool IsRequired);

public record ProductDetailsResponseDto(
    ProductResponseDto Product,
    List<ProductIngredientOptionDto> Ingredients);

public record ProductIngredientOptionDto(
    Guid IngredientId,
    string IngredientName,
    decimal Price,
    bool IsDefault,
    bool IsRemovable,
    bool IsRequired);
