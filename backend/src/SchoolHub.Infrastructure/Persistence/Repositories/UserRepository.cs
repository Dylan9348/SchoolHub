
using Microsoft.EntityFrameworkCore;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Interfaces.Repositories;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Infrastructure.Persistence.Repositories;

public class UserRepository(
    AppDbContext context
) : IUserRepository
{
    public void Add(SchoolHubUser user)
    {
        context.Add(user);
    }

    public async Task<bool> ExistsAsync(Username username, CancellationToken cancellationToken = default)
        => await context.Users.AnyAsync(u => u.Username.Value == username.Value, cancellationToken);

    public async Task<bool> ExistsAsync(Email email, CancellationToken cancellationToken = default)
        => await context.Users.AnyAsync(u => u.Email.Value == email.Value, cancellationToken);
}
