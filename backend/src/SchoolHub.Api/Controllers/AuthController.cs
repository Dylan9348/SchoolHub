using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SchoolHub.Api.RateLimiting;
using SchoolHub.Application.Users.Commands.CreateUser;
using SchoolHub.Application.Users.Commands.Login;
using SchoolHub.Domain.Policies;

namespace SchoolHub.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(ISender sender) : Controller
{
    /// <summary>
    /// Creates a new user account.
    /// </summary>
    /// <response code="201">User created</response>
    /// <response code="400">Invalid input data</response>
    /// <response code="409">Username or email already taken</response>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] CreateUserCommand request,
        CancellationToken cancellationToken
    )
    {
        await sender.Send(request, cancellationToken);

        return Created();
    }

    /// <summary>
    /// Gets the access token and refresh token.
    /// </summary>
    [EnableRateLimiting(RateLimitPolicies.Login)]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await sender.Send(request, cancellationToken);
    
        Response.Cookies.Append("refresh_token", result.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/auth/refresh",
            Expires = DateTimeOffset.UtcNow + RefreshTokenPolicy.LifeTime
        });

        return Ok(new { result.Jwt });
    }
}
