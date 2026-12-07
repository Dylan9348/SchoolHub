
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;

namespace SchoolHub.Domain.ValueObjects;

public sealed record PasswordHash
{
    public byte[] Hash { get; private set; }

    private PasswordHash(byte[] hash) => Hash = hash;

    public static PasswordHash Create(byte[]? hash)
    {
        if (hash is null || hash.Length <= 0)
            throw new BusinessRuleValidationException(
                DomainError.Required(
                    nameof(PasswordHash)
                )
            );
        
        return new PasswordHash(hash);
    }
}
