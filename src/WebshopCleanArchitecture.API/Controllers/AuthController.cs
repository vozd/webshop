using Microsoft.AspNetCore.Mvc;
using WebshopCleanArchitecture.Application.Auth.Services;

namespace WebshopCleanArchitecture.API.Controllers;

[ApiController]
[Route("auth")]
public sealed class AuthController(ICmsAuthService cmsAuthService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Username and password are required." });
        }

        var result = await cmsAuthService.AuthenticateAsync(request.Username, request.Password, cancellationToken);
        return result is null
            ? Unauthorized(new { message = "Invalid username or password." })
            : Ok(result);
    }

    public sealed record LoginRequest(string Username, string Password);
}
