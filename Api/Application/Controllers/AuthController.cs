namespace QuickBite.Api.Application.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>Registers a customer account and returns its JWT.</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await authService.Register(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    /// <summary>Authenticates a user and returns its JWT.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request, CancellationToken cancellationToken)
    {
        var response = await authService.Login(request, cancellationToken);
        if (response is null)
            return Unauthorized(new { message = "Email və ya şifrə yanlışdır." });

        return Ok(response);
    }
}
