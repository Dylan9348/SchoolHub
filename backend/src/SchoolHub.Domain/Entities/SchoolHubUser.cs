using System.Diagnostics.CodeAnalysis;
using SchoolHub.Domain.Common;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Domain.Entities;

public class SchoolHubUser : BaseEntity
{
    public Username Username { get; private set; } = default!;
    public PasswordHash PasswordHash { get; private set; } = default!;
    public Email Email { get; private set; } = default!;

    public DateTime? LastLoginAt { get; private set; }

    public ICollection<RefreshToken> RefreshTokens { get; private init; } = [];

    public short FailedLoginAttempts { get; private set; }
    public DateTimeOffset? LockoutEnd { get; private set; }

    private SchoolHubUser() { }

    public SchoolHubUser(Username username, PasswordHash passwordHash, Email email)
    {
        ArgumentNullException.ThrowIfNull(username);
        ArgumentNullException.ThrowIfNull(passwordHash);
        ArgumentNullException.ThrowIfNull(email);

        Username = username;
        PasswordHash = passwordHash;
        Email = email;
    }

    public void ChangeUsername(Username username)
    {
        ArgumentNullException.ThrowIfNull(username);

        Username = username;
    }

    public void ChangePassword(PasswordHash passwordHash)
    {
        ArgumentNullException.ThrowIfNull(passwordHash);

        PasswordHash = passwordHash;
    }

    public void ChangeEmail(Email email)
    {
        ArgumentNullException.ThrowIfNull(email);

        Email = email;
    }

    public void RecordLogin(DateTime utcNow) => LastLoginAt = utcNow;

    public bool IsLockedout(DateTimeOffset now) => LockoutEnd > now;

    public void RecordFailedLogin(DateTimeOffset now)
    {
        FailedLoginAttempts++;

        if (FailedLoginAttempts >= 10)
        {
            LockoutEnd = now.AddMinutes(5);
            FailedLoginAttempts = 0;
        }
    }

    public void ResetFailedLogins()
    {
        FailedLoginAttempts = 0;
        LockoutEnd = null;
    }
}
