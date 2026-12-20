using AwesomeAssertions;
using AwesomeAssertions.Execution;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Policies;

namespace SchoolHub.Domain.Tests.Entities;

public class RefreshTokenTests
{
    private static readonly DateTime FixedUtcNow = new(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc);

    private static RefreshToken CreateToken(DateTime utcNow)
    {
        var hash = new string('a', RefreshTokenPolicy.TokenLength);

        return RefreshToken.Create(Guid.NewGuid(), hash, utcNow);
    }

    [Fact]
    public void Create_WithValidArguments_ShouldInitializeToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var hash = new string('b', RefreshTokenPolicy.TokenLength);

        // Act
        var token = RefreshToken.Create(userId, hash, FixedUtcNow);

        // Assert
        using var scope = new AssertionScope();
        token.UserId.Should().Be(userId);
        token.TokenHash.Should().Be(hash);
        token.Revoked.Should().BeFalse();
        token.ExpiresAt.Should().Be(FixedUtcNow + RefreshTokenPolicy.LifeTime);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(1, true)]
    public void IsExpired_WithDateAroundExpiration_ShouldReturnExpected(
        int offsetTicks,
        bool expected
    )
    {
        // Arrange
        var token = CreateToken(FixedUtcNow);
        var date = token.ExpiresAt.AddTicks(offsetTicks);

        // Act
        var isExpired = token.IsExpired(date);

        // Assert
        isExpired.Should().Be(expected);
    }

    [Theory]
    [InlineData(false, -1, true)]
    [InlineData(true, -1, false)]
    [InlineData(false, 0, false)]
    [InlineData(true, 0, false)]
    public void IsValid_WithRevocationAndExpirationCombinations_ShouldReturnExpected(
        bool revoked,
        int offsetTicks,
        bool expected
    )
    {
        // Arrange
        var token = CreateToken(FixedUtcNow);
        if (revoked)
        {
            token.Revoke();
        }

        var date = token.ExpiresAt.AddTicks(offsetTicks);

        // Act
        var isValid = token.IsValid(date);

        // Assert
        isValid.Should().Be(expected);
    }
}
