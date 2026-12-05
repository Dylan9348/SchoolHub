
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
        if (TryCreate(input, out var username, out var error))
            return username;

        throw new BusinessRuleValidationException(error);        
    }

    public static bool TryCreate(
        string? input, 
        [NotNullWhen(true)] out Username? username, 
        [NotNullWhen(false)] out DomainError? error
    )
    {
        username = null;
        error = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            error = DomainError.Required(nameof(Username));
            return false;
        }

        if (input.Length < MinLength)
        {
            error = DomainError.TooShort(nameof(Username), MinLength);
            return false;
        }

        if (input.Length > MaxLength)
        {
            error = DomainError.TooLong(nameof(Username), MaxLength);
            return false;
        }

        if (!AllowedCharacters().IsMatch(input))
        {
            error = DomainError.InvalidCharacters(nameof(Username), "Username can only contain letters, numbers and underscores.");
            return false;
        }
        
        username = new(input);
        return true;
    }

    [GeneratedRegex(@"^[a-zA-Z0-9_]+\z")]
    private static partial Regex AllowedCharacters();
}
