
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;

namespace SchoolHub.Domain.ValueObjects;

public sealed partial record Username
{
    public const int MaxLength = 25;
    public const int MinLength = 6;

    public string Value { get; }

    private Username(string username) => Value = username;

    public static Username Create(string? input)
    {

        if (string.IsNullOrWhiteSpace(input))
            throw new BusinessRuleValidationException(
                DomainError.Required(
                    nameof(Username)
                )
            );

        var value = input.Trim();

        if (value.Length < MinLength)
            throw new BusinessRuleValidationException(DomainError.TooShort(
                    nameof(Username), 
                    MinLength
                )
            );

        if (value.Length > MaxLength)
            throw new BusinessRuleValidationException(
                DomainError.TooLong(
                    nameof(Username), 
                    MaxLength
                )
            );

        if (!AllowedCharacters().IsMatch(value))
            throw new BusinessRuleValidationException(
                DomainError.InvalidCharacters(
                    nameof(Username), 
                    "Username can only contain letters, numbers and underscores."
                )
            );
        
        return new Username(value);
    }

    [GeneratedRegex(@"^[a-zA-Z0-9_]+\z")]
    private static partial Regex AllowedCharacters();
}
