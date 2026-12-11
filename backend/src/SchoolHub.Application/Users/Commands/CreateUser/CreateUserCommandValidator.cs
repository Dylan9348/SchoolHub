using FluentValidation;
using SchoolHub.Application.Validation;
using SchoolHub.Domain.Policies;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Application.Users.Commands.CreateUser;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public const string InvalidUsernameCharactersMessage = "Username only can contain letters, numbers and underscores.";

    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.Username)
            .Must(u => u == u.Trim())
            .WithMessage(ValidationMessages.Trimmed)

            .MaximumLength(Username.MaxLength)
            .WithMessage(ValidationMessages.MaxLength)

            .MinimumLength(Username.MinLength)
            .WithMessage(ValidationMessages.MinLength)

            .Matches(@"^[a-zA-Z0-9_]+\z")
            .WithMessage(InvalidUsernameCharactersMessage)
            .When(x => !string.IsNullOrWhiteSpace(x.Username));

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.Password)
            .Must(p => p == p.Trim())
            .WithMessage(ValidationMessages.Trimmed)

            .MaximumLength(PasswordPolicy.MaxLength)
            .WithMessage(ValidationMessages.MaxLength)

            .MinimumLength(PasswordPolicy.MinLength)
            .WithMessage(ValidationMessages.MinLength)

            .Must(PasswordPolicy.HasUppercase)
            .WithMessage(ValidationMessages.MissingUppercaseMessage)

            .Must(PasswordPolicy.HasLowercase)
            .WithMessage(ValidationMessages.MissingLowercaseMessage)

            .Must(PasswordPolicy.HasDigit)
            .WithMessage(ValidationMessages.MissingDigitMessage)
            .When(x => !string.IsNullOrWhiteSpace(x.Password));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required)

            .EmailAddress()
            .WithMessage(ValidationMessages.EmailFormat);
    }
}