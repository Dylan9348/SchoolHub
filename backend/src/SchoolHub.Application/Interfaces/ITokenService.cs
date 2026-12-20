using SchoolHub.Domain.Entities;

namespace SchoolHub.Application.Interfaces;

public interface ITokenService
{
    string GenerateJwt(SchoolHubUser user);
    (RefreshToken RefreshTokenEntity, string Token) GenerateRefreshToken(SchoolHubUser user);
}
