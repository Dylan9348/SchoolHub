
using SchoolHub.Domain.Entities;

namespace SchoolHub.Domain.Interfaces.Repositories;

public interface IUserRepository
{
    void Add(SchoolHubUser user);
}
