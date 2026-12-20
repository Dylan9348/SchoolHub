using System.Security.Cryptography;
using System.Text;
using SchoolHub.Application.Interfaces;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Policies;

namespace SchoolHub.Infrastructure.Services;

public class TokenService(TimeProvider timeProvider) : ITokenService
{
    public string GenerateJwt(SchoolHubUser user)
    {
        throw new NotImplementedException();
    }

    public string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public (RefreshToken RefreshTokenEntity, string Token) GenerateRefreshToken(SchoolHubUser user)
    {
        const string validCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890-_";

        var token = RandomNumberGenerator.GetString(
            validCharacters,
            RefreshTokenPolicy.TokenLength
        );

        var refreshToken = RefreshToken.Create(
            user.Id,
            HashToken(token),
            timeProvider.GetUtcNow().UtcDateTime
        );

        return (refreshToken, token);
    }
}
