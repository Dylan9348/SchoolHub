
using AwesomeAssertions;
using SchoolHub.Infrastructure.Services;

namespace SchoolHub.Infrastructure.Tests.Services;

public class PasswordHasherServiceTests
{
    private readonly PasswordHasherService _passwordHasher = new();

    [Fact]
    public void Hash_ShouldNotReturnPlainTextPassword()
    {
        // Arrange
        var password = "I_Hate_Tests_2020";

        // Act
        var hash = _passwordHasher.Hash(password);

        // Assert
        hash.Value.Should().NotBe(password);
    }

    [Fact]
    public void Hash_WithSamePassword_ShouldNotBeEquals()
    {
        // Arrange
        var password = "I_Love_Ponys2026";

        // Act
        var hash1 = _passwordHasher.Hash(password);
        var hash2 = _passwordHasher.Hash(password);

        // Assert
        hash1.Value.Should().NotBe(hash2.Value);
    }

    [Fact]
    public void Verify_WithCorrectPassword_ShouldReturnTrue()
    {
        // Arrange
        var password = "SIX_SEVEN_67";
        var hash = _passwordHasher.Hash(password);

        // Act
        var isCorrect = _passwordHasher.Verify(password, hash);

        // Assert
        isCorrect.Should().BeTrue();
    }

    [Fact]
    public void Hash_WithNullPassword_ShouldThrowArgumentNullException()
    {
        // Act
        var act = () => _passwordHasher.Hash(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }
}