using SchoolHub.Domain.Entities;

namespace SchoolHub.Application.Interfaces;

public interface ITokenRepository
{
    void AddRefreshToken(RefreshToken refreshToken);
    Task<RefreshToken> GetRefreshTokenAsync(Guid id);
}
