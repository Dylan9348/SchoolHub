using SchoolHub.Domain.Entities;

namespace SchoolHub.Application.Interfaces;

public interface ITokenService
{
    string GenerateJwt(SchoolHubUser user);
    string HashToken(string token);
    (RefreshToken RefreshTokenEntity, string Token) GenerateRefreshToken(SchoolHubUser user);
}
