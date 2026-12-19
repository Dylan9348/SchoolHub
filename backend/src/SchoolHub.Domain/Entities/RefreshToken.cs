using SchoolHub.Domain.Common;
using SchoolHub.Domain.Policies;

namespace SchoolHub.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; init; }
    public SchoolHubUser User { get; private set; } = default!;

    public string TokenHash { get; init; } = default!;

    public bool Revoked { get; private set; } = false;

    public DateTime ExpiresAt { get; init; }

    public void Revoke() => Revoked = true;

    public bool IsExpired(DateTime utcNow) => ExpiresAt <= utcNow;

    public bool IsValid(DateTime utcNow) => !Revoked && !IsExpired(utcNow);

    private RefreshToken() { }

    public static RefreshToken Create(Guid userId, string hash, DateTime utcNow) =>
        new()
        {
            UserId = userId,
            TokenHash = hash,
            ExpiresAt = utcNow + RefreshTokenPolicy.LifeTime,
        };
}
