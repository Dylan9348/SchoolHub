
using MediatR;

namespace SchoolHub.Application.Users.Commands.CreateUser;

public sealed record CreateUserCommand(
    string Username,
    string Password,
    string Email
) : IRequest<Guid>;
