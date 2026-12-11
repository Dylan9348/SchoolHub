
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Interfaces.Repositories;

namespace SchoolHub.Infrastructure.Persistence.Repositories;

public class UserRepository(
    AppDbContext context
) : IUserRepository
{
    public void Add(SchoolHubUser user)
    {
        context.Add(user);
    }
}
