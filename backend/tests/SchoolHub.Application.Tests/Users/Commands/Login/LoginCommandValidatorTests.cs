using AwesomeAssertions;
using AwesomeAssertions.Execution;
using SchoolHub.Application.Users.Commands.Login;
using SchoolHub.Application.Validation;
using SchoolHub.Domain.Policies;

namespace SchoolHub.Application.Tests.Users.Commands.Login;

public class LoginCommandValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    private static LoginCommand ValidCommand() => new("user_123", "Password1");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("        ")]
    [InlineData("\t")]
    [InlineData("\n")]
    [InlineData("\u00A0")]
    public void Validate_IdentityWithMissingValue_ShouldHaveRequiredError(string? value)
    {
        // Arrange
        var command = ValidCommand() with { Identity = value! };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(LoginCommand.Identity)
                && e.ErrorCode == ValidationCodes.Required
            );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("        ")]
    [InlineData("\t")]
    [InlineData("\n")]
    [InlineData("\u00A0")]
    public void Validate_PasswordWithMissingValue_ShouldHaveRequiredError(string? value)
    {
        // Arrange
        var command = ValidCommand() with { Password = value! };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result
            .Errors.Should()
            .Contain(e =>
                e.PropertyName == nameof(LoginCommand.Password)
                && e.ErrorCode == ValidationCodes.Required
            );
    }

    [Fact]
    public void Validate_WithBothValuesMissing_ShouldHaveOnlyRequiredErrors()
    {
        // Arrange
        var command = ValidCommand() with { Identity = "", Password = "" };

        // Act
        var result = _validator.Validate(command);

        // Assert
        using var scope = new AssertionScope();
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(2);
        result.Errors.Should().OnlyContain(e => e.ErrorCode == ValidationCodes.Required);
        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(LoginCommand.Identity));
        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(LoginCommand.Password));
    }

    [Theory]
    [InlineData("  user_123  ")]
    [InlineData("\tuser_123\t")]
    [InlineData("\r\nuser_123\r\n")]
    [InlineData("\u00A0user_123\u00A0")]
    public void Validate_IdentityWithSurroundingWhitespace_ShouldNotHaveErrors(string value)
    {
        // Arrange
        var command = ValidCommand() with { Identity = value };

        // Act
        var result = _validator.Validate(command);

        // Assert
        // Login does not trim the identity, so the padded value is accepted here.
        result.Errors.Should().NotContain(e => e.PropertyName == nameof(LoginCommand.Identity));
    }

    [Theory]
    [InlineData("  Password1  ")]
    [InlineData("\tPassword1\t")]
    [InlineData("\r\nPassword1\r\n")]
    [InlineData("\u00A0Password1\u00A0")]
    public void Validate_PasswordWithSurroundingWhitespace_ShouldNotHaveErrors(string value)
    {
        // Arrange
        var command = ValidCommand() with { Password = value };

        // Act
        var result = _validator.Validate(command);

        // Assert
        // Login does not trim the password, so the padded value is accepted here.
        result.Errors.Should().NotContain(e => e.PropertyName == nameof(LoginCommand.Password));
    }

    [Theory]
    [InlineData("user_123")]
    [InlineData("user@example.com")]
    [InlineData("USER_123")]
    public void Validate_IdentityWithAnyNonEmptyValue_ShouldSucceed(string value)
    {
        // Arrange
        var command = ValidCommand() with { Identity = value };

        // Act
        var result = _validator.Validate(command);

        // Assert
        // Login accepts either an email or a username and enforces no format rule.
        result.Errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData("Password1")]
    [InlineData("x")]
    public void Validate_PasswordWithAnyNonEmptyValue_ShouldSucceed(string value)
    {
        // Arrange
        var command = ValidCommand() with { Password = value };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_PasswordLongerThanPolicyMaximum_ShouldSucceed()
    {
        // Arrange
        // Login does not enforce the creation-time password policy.
        var command = ValidCommand() with
        {
            Password = new string('a', PasswordPolicy.MaxLength + 1),
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.Errors.Should().BeEmpty();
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
