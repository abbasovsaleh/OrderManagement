namespace QuickBite.Api.Application.DTOs;

public record CategoryCreateDto(
    [Required, MaxLength(120)] string Name,
    [MaxLength(500)] string Description);

public record CategoryUpdateDto(
    [Required, MaxLength(120)] string Name,
    [MaxLength(500)] string Description,
    bool IsActive);

public record CategoryResponseDto(
    Guid Id,
    string Name,
    string Description,
    bool IsActive);
