using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Microsoft.Extensions.Time.Testing;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Policies;
using SchoolHub.Domain.ValueObjects;
using SchoolHub.Infrastructure.Options;
using SchoolHub.Infrastructure.Services;

namespace SchoolHub.Infrastructure.Tests.Services;

public sealed class TokenServiceTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);

    private readonly FakeTimeProvider _timeProvider = new(FixedNow);
    private readonly TokenService _sut;

    public TokenServiceTests()
    {
        _sut = new(
            _timeProvider,
            Microsoft.Extensions.Options.Options.Create(
                new JwtOptions
                {
                    Secret = "test-secret-key-with-at-least-32-characters",
                    Issuer = "test-issuer",
                    Audience = "test-audience",
                    ExpirationMinutes = 60,
                }
            )
        );
    }

    private static SchoolHubUser CreateUser() =>
        new(
            Username.Create("test_user"),
            PasswordHash.Create("hashed-password"),
            Email.Create("test@example.com")
        );

    [Fact]
    public void HashToken_WithKnownInput_ShouldReturnKnownSha256Digest()
    {
        // Act
        var hash = _sut.HashToken("abc");

        // Assert
        hash.Should().Be("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD");
    }

    [Fact]
    public void HashToken_WithSameInput_ShouldBeDeterministicAndCaseSensitive()
    {
        // Act
        var first = _sut.HashToken("token-value");
        var second = _sut.HashToken("token-value");
        var upperCase = _sut.HashToken("TOKEN-VALUE");

        // Assert
        using var scope = new AssertionScope();
        first.Should().Be(second);
        first.Should().NotBe(upperCase);
    }

    [Fact]
    public void HashToken_ShouldReturnHexDigestThatDoesNotExposePlainText()
    {
        // Arrange
        var token = "plain-refresh-token-value";

        // Act
        var hash = _sut.HashToken(token);

        // Assert
        using var scope = new AssertionScope();
        hash.Should().NotContain(token);
        hash.Should().MatchRegex("^[0-9A-F]{64}$");
    }

    [Fact]
    public void HashToken_WithEmptyString_ShouldReturnKnownSha256Digest()
    {
        // Act
        var hash = _sut.HashToken(string.Empty);

        // Assert
        hash.Should().Be("E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855");
    }

    [Fact]
    public void GenerateRefreshToken_ShouldReturnUrlSafeTokenOfConfiguredLength()
    {
        // Arrange
        var user = CreateUser();

        // Act
        var (_, token) = _sut.GenerateRefreshToken(user);

        // Assert
        using var scope = new AssertionScope();
        token.Should().HaveLength(RefreshTokenPolicy.TokenLength);
        token.Should().MatchRegex("^[A-Za-z0-9_-]+$");
    }

    [Fact]
    public void GenerateRefreshToken_ShouldCreateValidEntityWithHashedToken()
    {
        // Arrange
        var user = CreateUser();

        // Act
        var (entity, token) = _sut.GenerateRefreshToken(user);

        // Assert
        using var scope = new AssertionScope();
        entity.UserId.Should().Be(user.Id);
        entity.TokenHash.Should().Be(_sut.HashToken(token));
        entity.TokenHash.Should().NotBe(token);
        entity.Revoked.Should().BeFalse();
        entity.ExpiresAt.Should().Be(FixedNow.UtcDateTime + RefreshTokenPolicy.LifeTime);
    }

    [Fact]
    public void GenerateRefreshToken_CalledTwice_ShouldGenerateUniqueTokens()
    {
        // Arrange
        var user = CreateUser();

        // Act
        var (firstEntity, firstToken) = _sut.GenerateRefreshToken(user);
        var (secondEntity, secondToken) = _sut.GenerateRefreshToken(user);

        // Assert
        using var scope = new AssertionScope();
        firstToken.Should().NotBe(secondToken);
        firstEntity.TokenHash.Should().NotBe(secondEntity.TokenHash);
        firstEntity.Should().NotBeSameAs(secondEntity);
    }
}
