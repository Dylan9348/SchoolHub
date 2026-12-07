
using System.Text.RegularExpressions;
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;

namespace SchoolHub.Domain.ValueObjects;

public sealed partial record Email
{
    public const int MaxLength = 254;
    public const int LocalPartMaxLength = 64;

    public string Value { get; }

    private Email(string email) => Value = email;

    public static Email Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new BusinessRuleValidationException(
                DomainError.Required(
                    nameof(Email)
                )
            );

        var value = input.Trim().ToLowerInvariant();

        if (value.Length > MaxLength)
            throw new BusinessRuleValidationException(
                DomainError.TooLong(
                    nameof(Email),
                    MaxLength
                )
            );

        if (!ValidFormat().IsMatch(value))
            throw new BusinessRuleValidationException(
                DomainError.InvalidFormat(
                    nameof(Email),
                    "Email format is invalid."
                )
            );

        // The regex guarantees exactly one '@', so IndexOf is safe here.
        if (value.IndexOf('@') > LocalPartMaxLength)
            throw new BusinessRuleValidationException(
                DomainError.TooLong(
                    $"{nameof(Email)} local part",
                    LocalPartMaxLength
                )
            );

        return new Email(value);
    }

    public override string ToString() => Value;

    // Local part: RFC 5322 "atext" characters separated by single dots.
    // Domain: DNS labels (1-63 chars, no leading/trailing hyphen), at least one dot.
    [
        GeneratedRegex(
            @"^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*" +
            @"@([a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?\.)+[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?\z",
            RegexOptions.CultureInvariant
        )
    ]
    private static partial Regex ValidFormat();
}
