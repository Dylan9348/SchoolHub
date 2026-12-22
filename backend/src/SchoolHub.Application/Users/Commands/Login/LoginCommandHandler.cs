using MediatR;
using Microsoft.Extensions.Logging;
using SchoolHub.Application.Interfaces;
using SchoolHub.Application.Security;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;
using SchoolHub.Domain.Interfaces;
using SchoolHub.Domain.Interfaces.Repositories;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Application.Users.Commands.Login;

public sealed class LoginCommandHandler(
    ILogger<LoginCommandHandler> logger,
    IUserRepository userRepository,
    IPasswordHasherService passwordHasherService,
    ITokenService tokenService,
    ITokenRepository tokenRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    DummyPasswordHash dummyHash
) : IRequestHandler<LoginCommand, LoginCommandResult>
{
    public async Task<LoginCommandResult> Handle(
        LoginCommand request,
        CancellationToken cancellationToken
    )
    {
        var identity = request.Identity;

        SchoolHubUser? user;

        try
        {
            if (identity.Contains('@'))
            {
                var email = Email.Create(identity);

                user = await userRepository.GetSchoolHubUserAsync(email, cancellationToken);
            }
            else
            {
                var username = Username.Create(identity);

                user = await userRepository.GetSchoolHubUserAsync(username, cancellationToken);
            }
        }
        catch (BusinessRuleValidationException)
        {
            throw new DomainException(DomainError.InvalidCredentials());
        }

        var hash = user?.PasswordHash ?? dummyHash.Value;

        var correctPassword = passwordHasherService.Verify(request.Password, hash);

        if (user is null || user.IsLockedout(timeProvider.GetUtcNow()))
            throw new DomainException(DomainError.InvalidCredentials());

        if (!correctPassword)
        {
            user.RecordFailedLogin(timeProvider.GetUtcNow());
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new DomainException(DomainError.InvalidCredentials());
        }

        user.ResetFailedLogins();

        var jwt = tokenService.GenerateJwt(user);
        var (refreshTokenEntity, token) = tokenService.GenerateRefreshToken(user);

        user.RecordLogin(timeProvider.GetUtcNow().UtcDateTime);

        tokenRepository.AddRefreshToken(refreshTokenEntity);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("{Username} has logged in.", user.Username);

        return new LoginCommandResult(jwt, token);
    }
}
