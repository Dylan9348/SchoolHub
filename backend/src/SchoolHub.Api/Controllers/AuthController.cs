using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolHub.Application.Users.Commands.CreateUser;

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
}
