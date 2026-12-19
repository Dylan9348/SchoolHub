using Microsoft.EntityFrameworkCore;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Interfaces.Repositories;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Infrastructure.Persistence.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public void Add(SchoolHubUser user)
    {
        context.Add(user);
    }

    public async Task<bool> ExistsAsync(
        Username username,
        CancellationToken cancellationToken = default
    ) => await context.Users.AnyAsync(u => u.Username == username, cancellationToken);

    public async Task<bool> ExistsAsync(
        Email email,
        CancellationToken cancellationToken = default
    ) => await context.Users.AnyAsync(u => u.Email == email, cancellationToken);

    public async Task<SchoolHubUser?> GetSchoolHubUserAsync(
        Username username,
        CancellationToken cancellationToken = default
    ) => await context.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public async Task<SchoolHubUser?> GetSchoolHubUserAsync(
        Email email,
        CancellationToken cancellationToken = default
    ) => await context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
}
