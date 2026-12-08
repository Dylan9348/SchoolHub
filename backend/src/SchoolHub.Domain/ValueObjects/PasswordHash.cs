
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;

namespace SchoolHub.Domain.ValueObjects;

public sealed record PasswordHash
{
    public string Hash { get; private set; }

    private PasswordHash(string hash) => Hash = hash;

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
