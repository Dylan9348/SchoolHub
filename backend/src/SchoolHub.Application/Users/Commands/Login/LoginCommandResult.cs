
using SchoolHub.Domain.Entities;

namespace SchoolHub.Application.Users.Commands.Login;

public record LoginCommandResult(string Jwt, RefreshToken RefreshToken);
