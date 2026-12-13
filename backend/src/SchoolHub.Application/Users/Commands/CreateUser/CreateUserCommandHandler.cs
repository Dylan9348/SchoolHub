
using MediatR;
using SchoolHub.Application.Interfaces;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;
using SchoolHub.Domain.Interfaces;
using SchoolHub.Domain.Interfaces.Repositories;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Application.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler(
    IPasswordHasherService passwordHasher,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<CreateUserCommand, SchoolHubUser>
{
    public async Task<SchoolHubUser> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken = default
    )
    {
        var username = Username.Create(request.Username);
        var email = Email.Create(request.Email);
        var passwordHash = passwordHasher.Hash(request.Password);

        var usernameTaken = await userRepository.ExistsAsync(username, cancellationToken);

        if (usernameTaken)
            throw new BusinessRuleValidationException(DomainError.AlreadyTaken(nameof(Username)));

        var emailTaken = await userRepository.ExistsAsync(email, cancellationToken);

        if (emailTaken)
            throw new BusinessRuleValidationException(DomainError.AlreadyTaken(nameof(Email)));

        var user = new SchoolHubUser(username, passwordHash, email);

        userRepository.Add(user);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return user;
    }
}
