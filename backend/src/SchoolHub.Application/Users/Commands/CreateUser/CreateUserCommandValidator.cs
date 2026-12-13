using FluentValidation;
using SchoolHub.Application.Validation;
using SchoolHub.Domain.Policies;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Application.Users.Commands.CreateUser;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithErrorCode(ValidationCodes.Required)
            .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.Username)
            .Must(u => u == u.Trim())
            .WithErrorCode(ValidationCodes.NoTrimmed)
            .WithMessage(ValidationMessages.Trimmed)

            .MaximumLength(Username.MaxLength)
            .WithErrorCode(ValidationCodes.TooLong)
            .WithMessage(ValidationMessages.MaxLength)

            .MinimumLength(Username.MinLength)
            .WithErrorCode(ValidationCodes.TooShort)
            .WithMessage(ValidationMessages.MinLength)

            .Matches(@"^[a-zA-Z0-9_]+\z")
            .WithErrorCode(ValidationCodes.InvalidCharacters)
            .WithMessage(ValidationMessages.InvalidCharactersMessageLettersNumbersAndUnderscores)
            .When(x => !string.IsNullOrWhiteSpace(x.Username));

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithErrorCode(ValidationCodes.Required)
            .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.Password)
            .Must(p => p == p.Trim())
            .WithErrorCode(ValidationCodes.NoTrimmed)
            .WithMessage(ValidationMessages.Trimmed)

            .MaximumLength(PasswordPolicy.MaxLength)
            .WithErrorCode(ValidationCodes.TooLong)
            .WithMessage(ValidationMessages.MaxLength)

            .MinimumLength(PasswordPolicy.MinLength)
            .WithErrorCode(ValidationCodes.TooShort)
            .WithMessage(ValidationMessages.MinLength)

            .Must(PasswordPolicy.HasUppercase)
            .WithErrorCode(ValidationCodes.MissingUppercase)
            .WithMessage(ValidationMessages.MissingUppercaseMessage)

            .Must(PasswordPolicy.HasLowercase)
            .WithErrorCode(ValidationCodes.MissingLowercase)
            .WithMessage(ValidationMessages.MissingLowercaseMessage)

            .Must(PasswordPolicy.HasDigit)
            .WithErrorCode(ValidationCodes.MissingDigit)
            .WithMessage(ValidationMessages.MissingDigitMessage)
            .When(x => !string.IsNullOrWhiteSpace(x.Password));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithErrorCode(ValidationCodes.Required)
            .WithMessage(ValidationMessages.Required)

            .EmailAddress()
            .WithErrorCode(ValidationCodes.InvalidFormat)
            .WithMessage(ValidationMessages.EmailFormat);
    }
}