using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SchoolHub.Application.Interfaces;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Policies;

namespace SchoolHub.Infrastructure.Services;

public class TokenService(TimeProvider timeProvider) : ITokenService
{
    private static string GetEnvVar(string name)
        => Environment.GetEnvironmentVariable(name)
            ?? throw new InvalidOperationException(name);

    public string GenerateJwt(SchoolHubUser user)
    {
        var audience = GetEnvVar("JWT_AUDIENCE");
        var issuer = GetEnvVar("JWT_ISSUER");
        var minutes = int.Parse(GetEnvVar("JWT_EXPIRATION_MINUTES"));
        var secret = GetEnvVar("JWT_SECRET");

        var claims = new Claim[]
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Name, user.Username.Value),
            new(JwtRegisteredClaimNames.Email, user.Email.Value),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Audience = audience,
            Issuer = issuer,
            Expires = timeProvider.GetUtcNow().UtcDateTime.AddMinutes(minutes),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    public string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public (RefreshToken RefreshTokenEntity, string Token) GenerateRefreshToken(SchoolHubUser user)
    {
        const string validCharacters =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890-_";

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
