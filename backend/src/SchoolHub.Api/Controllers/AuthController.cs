
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolHub.Application.Users.Commands.CreateUser;

namespace SchoolHub.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(
    ISender sender
) : Controller
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CreateUserCommand request, CancellationToken cancellationToken)
    {
        await sender.Send(request, cancellationToken);

        return Created();
    }
}