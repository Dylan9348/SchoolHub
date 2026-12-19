using MediatR;

namespace SchoolHub.Application.Users.Commands.Login;

public record LoginCommand(string Identity, string Password) : IRequest<LoginCommandResult>;
