namespace QuickBite.Api.Application.Interfaces;

public interface IJwtTokenService
{
    string CreateToken(User user);
}

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
