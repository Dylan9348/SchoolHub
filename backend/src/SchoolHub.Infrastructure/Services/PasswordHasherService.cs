
using SchoolHub.Application.Interfaces;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Infrastructure.Services;

public class PasswordHasherService : IPasswordHasherService
{
    public PasswordHash Hash(string password)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(password);

        return PasswordHash.Create(hash);
    }

    public bool Verify(string password, PasswordHash passwordHash)
    {
        var isCorrect = BCrypt.Net.BCrypt.Verify(password, passwordHash.Value);
        return isCorrect;
    }
}
