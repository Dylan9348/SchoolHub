using AwesomeAssertions;
using AwesomeAssertions.Execution;
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Domain.Tests.ValueObjects;

public class UsernameTests
{
    [Fact]
    public void Create_WithMinimumLength_ShouldSucceed()
    {
        // Arrange
        var minimum = new string('a', Username.MinLength);

        // Act
        var username = Username.Create(minimum);

        // Assert
        username.Value.Should().Be(minimum);
    }

    [Fact]
    public void Create_WithTooShortLength_ShouldThrowTooShort()
    {
        // Arrange
        var tooShort = new string('a', Username.MinLength - 1);

        // Act
        var act = () => Username.Create(tooShort);

        // Assert
        act.Should()
            .Throw<BusinessRuleValidationException>()
            .Which.Error.Type.Should()
            .Be(ErrorType.TooShort);
    }

    [Fact]
    public void Create_WithMaximumLength_ShouldSucceed()
    {
        // Arrange
        var maximum = new string('a', Username.MaxLength);

        // Act
        var username = Username.Create(maximum);

        // Assert
        username.Value.Should().Be(maximum);
    }

    [Fact]
    public void Create_WithTooLongLength_ShouldThrowTooLong()
    {
        // Arrange
        var tooLong = new string('a', Username.MaxLength + 1);

        // Act
        var act = () => Username.Create(tooLong);

        // Assert
        act.Should()
            .Throw<BusinessRuleValidationException>()
            .Which.Error.Type.Should()
            .Be(ErrorType.TooLong);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("        ")]
    [InlineData("")]
    public void Create_WithMissingValue_ShouldThrowRequired(string? value)
    {
        // Act
        var act = () => Username.Create(value);

        // Assert
        act.Should()
            .Throw<BusinessRuleValidationException>()
            .Which.Error.Type.Should()
            .Be(ErrorType.Required);
    }

    [Theory]
    [InlineData("a&b&c&d&e&f&g")]
    [InlineData("we're us")]
    [InlineData("hello, world")]
    [InlineData("Trixie Lulamoon")]
    [InlineData("José Ramón Pérez")]
    [InlineData("Hola-Mundo")]
    public void Create_WithInvalidCharacters_ShouldThrowInvalidCharacters(string value)
    {
        // Act
        var act = () => Username.Create(value);

        // Assert
        act.Should()
            .Throw<BusinessRuleValidationException>()
            .Which.Error.Type.Should()
            .Be(ErrorType.InvalidCharacters);
    }

    [Theory]
    [InlineData("  abcdef  ", "abcdef")]
    [InlineData("\tabcdef\t", "abcdef")]
    [InlineData("\nabcdef\n", "abcdef")]
    [InlineData("\r\nabcdef\r\n", "abcdef")]
    [InlineData("  user_123  ", "user_123")]
    [InlineData(" \t\nAbCdEf\r\n ", "AbCdEf")]
    [InlineData("\u00A0abcdef\u00A0", "abcdef")]
    public void Create_WithSurroundingWhitespace_ShouldTrimValue(string input, string expected)
    {
        // Arrange
        // (input and expected come from InlineData)

        // Act
        var username = Username.Create(input);

        // Assert
        username.Value.Should().Be(expected);
    }

    [Fact]
    public void Create_WithPaddedAndUnpaddedValue_ShouldBeEqual()
    {
        // Arrange
        var padded = Username.Create("  abcdef  ");
        var plain = Username.Create("abcdef");

        // Act
        var areEqual = padded == plain;

        // Assert
        using var scope = new AssertionScope();
        areEqual.Should().BeTrue();
        padded.Should().Be(plain);
        padded.GetHashCode().Should().Be(plain.GetHashCode());
    }
}
