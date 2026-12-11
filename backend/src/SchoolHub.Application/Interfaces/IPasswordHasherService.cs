
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Application.Interfaces;

public interface IPasswordHasherService
{
    PasswordHash Hash(string password);
    bool Verify(string password, PasswordHash passwordHash);
}