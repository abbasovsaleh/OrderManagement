namespace QuickBite.Api.Infrastructure.Services;
/// <summary>Hashes and verifies passwords with BCrypt.</summary>
public class BCryptPasswordService : IPasswordService
{
    /// <summary>Şifrəni BCrypt alqoritmi ilə hash formatına çevirir.</summary>
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    /// <summary>Daxil edilən şifrənin saxlanılan hash ilə uyğunluğunu yoxlayır.</summary>
    public bool Verify(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
