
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
            .Must(u => u == u.Trim())
            .WithMessage(ValidationMessages.Trimmed)

            .NotEmpty()
            .WithMessage(ValidationMessages.Required)

            .MaximumLength(Username.MaxLength)
            .WithMessage(ValidationMessages.MaxLength)

            .MinimumLength(Username.MinLength)
            .WithMessage(ValidationMessages.MinLength)

            .Matches(@"^[a-zA-Z0-9_]+\z")
            .WithMessage($"Username only can contain letters, numbers and underscores.");
        
        
        RuleFor(x => x.Password)
            .Must(p => p == p.Trim())
            .WithMessage(ValidationMessages.Trimmed)

            .MaximumLength(PasswordPolicy.MaxLength)
            .WithMessage(ValidationMessages.MaxLength)

            .MinimumLength(PasswordPolicy.MinLength)
            .WithMessage(ValidationMessages.MinLength)
            
            .Must(PasswordPolicy.HasUppercase)
            .WithMessage("Password must contain an uppercase letter.")

            .Must(PasswordPolicy.HasLowercase)
            .WithMessage("Password must contain a lowercase letter.")

            .Must(PasswordPolicy.HasDigit)
            .WithMessage("Password must contain a digit.");
        
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required)

            .EmailAddress()
            .WithMessage(ValidationMessages.EmailFormat);
    }
}
