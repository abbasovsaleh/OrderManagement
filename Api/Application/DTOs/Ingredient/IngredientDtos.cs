namespace QuickBite.Api.Application.DTOs;

public record IngredientDto(
    [Required, MaxLength(120)] string Name);

public record IngredientUpdateDto(
    [Required, MaxLength(120)] string Name,
    bool IsActive);

public record IngredientResponseDto(
    Guid Id,
    string Name,
    bool IsActive);
