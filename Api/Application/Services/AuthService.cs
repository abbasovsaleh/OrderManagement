namespace QuickBite.Api.Application.Services;

/// <summary>Applies registration rules and verifies login credentials.</summary>
public class AuthService(IAppRepository repository, IJwtTokenService tokenService,
    IPasswordService passwordService) : IAuthService
{
    /// <summary>Registers a customer with a BCrypt password hash and issues a JWT.</summary>
    public async Task<AuthResponseDto> Register(RegisterRequestDto dto, CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await repository.Query<User>().AnyAsync(user => user.Email == email, ct))
            throw new InvalidOperationException("Email artıq qeydiyyatdan keçib.");

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = passwordService.Hash(dto.Password),
            Role = UserRole.Customer
        };
        await repository.AddAsync(user, ct);
        try
        {
            await repository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException exception) when
            (exception.GetBaseException() is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new InvalidOperationException("Email artıq qeydiyyatdan keçib.");
        }

        return ToResponse(user);
    }

    /// <summary>Checks login credentials and issues a JWT for a valid account.</summary>
    public async Task<AuthResponseDto?> Login(LoginRequestDto dto, CancellationToken ct)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var user = await repository.Query<User>()
            .SingleOrDefaultAsync(account => account.Email == normalizedEmail, ct);
        if (user is null || !passwordService.Verify(dto.Password, user.PasswordHash))
            return null;

        return ToResponse(user);
    }

    private AuthResponseDto ToResponse(User user) =>
        new(user.Id, user.FullName, user.Email, user.Role.ToString(), tokenService.CreateToken(user));
}
