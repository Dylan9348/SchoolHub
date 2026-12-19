using AwesomeAssertions;
using AwesomeAssertions.Execution;
using SchoolHub.Application.Users.Commands.CreateUser;
using SchoolHub.Application.Validation;
using SchoolHub.Domain.Policies;
using SchoolHub.Domain.ValueObjects;
using Xunit;

namespace SchoolHub.Application.Tests.Users.Commands.CreateUser;

public class CreateUserCommandValidatorTests
{
    private readonly CreateUserCommandValidator _validator = new();

    private static CreateUserCommand ValidCommand() =>
        new("user_123", "Password1", "user@example.com");

    [Fact]
    public void Validate_UsernameWithTooShortLength_ShouldHaveTooShortError()
    {
        // Arrange
        var command = ValidCommand() with
        {
            Username = new string('a', Username.MinLength - 1),
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Username)
                && e.ErrorCode == ValidationCodes.TooShort
            );
    }

    [Fact]
    public void Validate_UsernameWithTooLongLength_ShouldHaveTooLongError()
    {
        // Arrange
        var command = ValidCommand() with
        {
            Username = new string('a', Username.MaxLength + 1),
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Username)
                && e.ErrorCode == ValidationCodes.TooLong
            );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("        ")]
    public void Validate_UsernameWithMissingValue_ShouldHaveRequiredError(string? value)
    {
        // Arrange
        var command = ValidCommand() with
        {
            Username = value!,
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Username)
                && e.ErrorCode == ValidationCodes.Required
            );
    }

    [Theory]
    [InlineData("  abcdef  ")]
    [InlineData("\tabcdef\t")]
    [InlineData("\r\nabcdef\r\n")]
    [InlineData("\u00A0abcdef\u00A0")]
    public void Validate_UsernameWithSurroundingWhitespace_ShouldHaveNoTrimmedError(string value)
    {
        // Arrange
        var command = ValidCommand() with
        {
            Username = value,
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Username)
                && e.ErrorCode == ValidationCodes.NoTrimmed
            );
    }

    [Theory]
    [InlineData("we're us")]
    [InlineData("José Ramón Pérez")]
    [InlineData("Hola-Mundo")]
    [InlineData("abcdef\n")]
    public void Validate_UsernameWithInvalidCharacters_ShouldHaveInvalidCharactersError(
        string value
    )
    {
        // Arrange
        var command = ValidCommand() with
        {
            Username = value,
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Username)
                && e.ErrorCode == ValidationCodes.InvalidCharacters
            );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("        ")]
    public void Validate_PasswordWithMissingValue_ShouldHaveRequiredError(string? value)
    {
        // Arrange
        var command = ValidCommand() with
        {
            Password = value!,
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Password)
                && e.ErrorCode == ValidationCodes.Required
            );
    }

    [Fact]
    public void Validate_PasswordWithTooShortLength_ShouldHaveTooShortError()
    {
        // Arrange
        var command = ValidCommand() with
        {
            Password = new string('a', PasswordPolicy.MinLength - 1),
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Password)
                && e.ErrorCode == ValidationCodes.TooShort
            );
    }

    [Fact]
    public void Validate_PasswordWithTooLongLength_ShouldHaveTooLongError()
    {
        // Arrange
        var command = ValidCommand() with
        {
            Password = new string('a', PasswordPolicy.MaxLength + 1),
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Password)
                && e.ErrorCode == ValidationCodes.TooLong
            );
    }

    [Theory]
    [InlineData("  Password1  ")]
    [InlineData("\tPassword1\t")]
    [InlineData("\u00A0Password1\u00A0")]
    public void Validate_PasswordWithSurroundingWhitespace_ShouldHaveNoTrimmedError(string value)
    {
        // Arrange
        var command = ValidCommand() with
        {
            Password = value,
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Password)
                && e.ErrorCode == ValidationCodes.NoTrimmed
            );
    }

    [Theory]
    [InlineData("password1")]
    [InlineData("password123")]
    public void Validate_PasswordWithoutUppercase_ShouldHaveMissingUppercaseError(string value)
    {
        // Arrange
        var command = ValidCommand() with
        {
            Password = value,
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Password)
                && e.ErrorCode == ValidationCodes.MissingUppercase
            );
    }

    [Theory]
    [InlineData("PASSWORD1")]
    [InlineData("PASSWORD123")]
    public void Validate_PasswordWithoutLowercase_ShouldHaveMissingLowercaseError(string value)
    {
        // Arrange
        var command = ValidCommand() with
        {
            Password = value,
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Password)
                && e.ErrorCode == ValidationCodes.MissingLowercase
            );
    }

    [Theory]
    [InlineData("Passwordd")]
    [InlineData("PasswordABC")]
    public void Validate_PasswordWithoutDigit_ShouldHaveMissingDigitError(string value)
    {
        // Arrange
        var command = ValidCommand() with
        {
            Password = value,
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Password)
                && e.ErrorCode == ValidationCodes.MissingDigit
            );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmailWithMissingValue_ShouldHaveRequiredError(string? value)
    {
        // Arrange
        var command = ValidCommand() with
        {
            Email = value!,
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Email)
                && e.ErrorCode == ValidationCodes.Required
            );
    }

    [Theory]
    [InlineData("plainaddress")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    public void Validate_EmailWithInvalidFormat_ShouldHaveInvalidFormatError(string value)
    {
        // Arrange
        var command = ValidCommand() with
        {
            Email = value,
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(CreateUserCommand.Email)
                && e.ErrorCode == ValidationCodes.InvalidFormat
            );
    }

    [Fact]
    public void Validate_WithValidCommand_ShouldSucceed()
    {
        // Arrange
        var command = ValidCommand();

        // Act
        var result = _validator.Validate(command);

        // Assert
        using var scope = new AssertionScope();
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }
}
