
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;

namespace SchoolHub.Domain.ValueObjects;

public sealed record PasswordHash
{
    public string Value { get; private set; }

    private PasswordHash(string hash) => Value = hash;

    public static PasswordHash Create(string? hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new BusinessRuleValidationException(
                DomainError.Required(
                    nameof(PasswordHash)
                )
            );
        
        return new PasswordHash(hash.Trim());
    }
}
