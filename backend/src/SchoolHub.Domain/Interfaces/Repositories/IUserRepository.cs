using SchoolHub.Domain.Entities;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Domain.Interfaces.Repositories;

public interface IUserRepository
{
    void Add(SchoolHubUser user);

    Task<bool> ExistsAsync(Username username, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Email email, CancellationToken cancellationToken = default);

    Task<SchoolHubUser?> GetSchoolHubUserAsync(
        Username username,
        CancellationToken cancellationToken = default
    );
    Task<SchoolHubUser?> GetSchoolHubUserAsync(
        Email email,
        CancellationToken cancellationToken = default
    );
}
