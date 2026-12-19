using FluentValidation;
using SchoolHub.Application.Validation;

namespace SchoolHub.Application.Users.Commands.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Identity)
            .NotEmpty()
            .WithErrorCode(ValidationCodes.Required)
            .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode(ValidationCodes.Required)
            .WithMessage(ValidationMessages.Required);
    }
}
