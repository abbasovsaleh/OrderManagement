namespace QuickBite.Api.Application.DTOs;

public record RegisterRequestDto(
    [Required, MaxLength(120)] string FullName,
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password);

public record LoginRequestDto(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record AuthResponseDto(
    Guid UserId,
    string FullName,
    string Email,
    string Role,
    string Token);
