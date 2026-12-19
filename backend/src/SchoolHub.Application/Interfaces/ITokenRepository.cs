using SchoolHub.Domain.Entities;

namespace SchoolHub.Application.Interfaces;

public interface ITokenRepository
{
    Task AddRefreshTokenAsync(RefreshToken refreshToken);
    Task<RefreshToken> GetRefreshTokenAsync(Guid id);
}
