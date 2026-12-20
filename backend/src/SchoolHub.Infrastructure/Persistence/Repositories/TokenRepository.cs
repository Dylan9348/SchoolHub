using SchoolHub.Application.Interfaces;
using SchoolHub.Domain.Entities;

namespace SchoolHub.Infrastructure.Persistence.Repositories;

public class TokenRepository(AppDbContext context) : ITokenRepository
{
    public void AddRefreshToken(RefreshToken refreshToken)
        => context.Add(refreshToken);
}
