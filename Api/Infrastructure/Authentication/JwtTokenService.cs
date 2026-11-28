namespace QuickBite.Api.Infrastructure.Authentication;
/// <summary>Creates JWT bearer tokens containing the user identifier and role.</summary>
public class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    /// <summary>İstifadəçinin ID və rolunu daşıyan JWT token yaradır.</summary>
    public string CreateToken(User user)
    {
        var secret = configuration["Jwt:Secret"];
        if (string.IsNullOrWhiteSpace(secret))
        {
            throw new InvalidOperationException("JWT secret konfiqurasiyası yoxdur.");
        }

        var secretBytes = Encoding.UTF8.GetBytes(secret);
        if (secretBytes.Length < 32)
        {
            throw new InvalidOperationException("JWT secret ən azı 32 byte olmalıdır.");
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Role, user.Role.ToString()),
            new(ClaimTypes.Name, user.FullName)
        };

        var signingKey = new SymmetricSecurityKey(secretBytes);
        var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            configuration["Jwt:Issuer"],
            configuration["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.AddHours(4),
            signingCredentials: signingCredentials);

        var tokenHandler = new JwtSecurityTokenHandler();
        return tokenHandler.WriteToken(token);
    }
}
