
using MediatR;
using SchoolHub.Domain.Entities;

namespace SchoolHub.Application.Users.Commands.CreateUser;

public sealed record CreateUserCommand(
    string Username,
    string Password,
    string Email
) : IRequest<SchoolHubUser?>;
