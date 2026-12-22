
using System.Security.Cryptography;
using SchoolHub.Application.Interfaces;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Application.Security;

/// <summary>
/// A valid hash of a random password, verified when the user doesn't exist,
/// so login takes a similar time whether or not the account exists.
/// </summary>
public sealed class DummyPasswordHash(IPasswordHasherService passwordHasherService)
{
    public PasswordHash Value { get; } = passwordHasherService.Hash(
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
    );
}
