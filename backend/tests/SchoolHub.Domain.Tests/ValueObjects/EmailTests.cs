using SchoolHub.Domain.ValueObjects;
using SchoolHub.Domain.Errors;
using AwesomeAssertions;
using AwesomeAssertions.Execution;
using SchoolHub.Domain.Exceptions;

namespace SchoolHub.Domain.Tests.ValueObjects;

public class EmailTests
{
    [Fact]
    public void Create_WithMaximumLength_ShouldSucceed()
    {
        // Arrange
        // 64 + 1 + 63 + 1 + 63 + 1 + 61 = 254 (Email.MaxLength)
        var maximum = new string('a', Email.LocalPartMaxLength)
                      + "@" + new string('b', 63)
                      + "." + new string('b', 63)
                      + "." + new string('b', 61);

        // Act
        var email = Email.Create(maximum);

        // Assert
        email.Value.Should().Be(maximum);
    }

    [Fact]
    public void Create_WithTooLongLength_ShouldThrowTooLong()
    {
        // Arrange
        // Same as the maximum, but the last label has one extra character (255 total)
        var tooLong = new string('a', Email.LocalPartMaxLength)
                      + "@" + new string('b', 63)
                      + "." + new string('b', 63)
                      + "." + new string('b', 62);

        // Act
        var act = () => Email.Create(tooLong);

        // Assert
        var error = act.Should()
            .Throw<BusinessRuleValidationException>()
            .Which.Error;

        using var scope = new AssertionScope();
        error.Type.Should().Be(ErrorType.TooLong);
        error.Field.Should().Be("Email");
    }

    [Fact]
    public void Create_WithMaximumLocalPartLength_ShouldSucceed()
    {
        // Arrange
        var maximum = new string('a', Email.LocalPartMaxLength) + "@domain.com";

        // Act
        var email = Email.Create(maximum);

        // Assert
        email.Value.Should().Be(maximum);
    }

    [Fact]
    public void Create_WithTooLongLocalPart_ShouldThrowTooLong()
    {
        // Arrange
        var tooLong = new string('a', Email.LocalPartMaxLength + 1) + "@domain.com";

        // Act
        var act = () => Email.Create(tooLong);

        // Assert
        var error = act.Should()
            .Throw<BusinessRuleValidationException>()
            .Which.Error;

        using var scope = new AssertionScope();
        error.Type.Should().Be(ErrorType.TooLong);
        error.Field.Should().Be("Email local part");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("        ")]
    [InlineData("")]
    public void Create_WithMissingValue_ShouldThrowRequired(string? value)
    {
        // Act
        var act = () => Email.Create(value);

        // Assert
        act.Should()
            .Throw<BusinessRuleValidationException>()
            .Which.Error.Type.Should().Be(ErrorType.Required);
    }

    public class InvalidFormatTests
    {
        [Theory]
        [InlineData("@domain.com")]
        [InlineData("user@")]
        [InlineData("@")]
        public void Create_WithEmptyParts_ShouldThrowInvalidFormat(string value)
        {
            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }

        [Theory]
        [InlineData("plainaddress")]
        [InlineData("user.domain.com")]
        [InlineData("user@@domain.com")]
        [InlineData("a@b@domain.com")]
        public void Create_WithInvalidAtSignCount_ShouldThrowInvalidFormat(string value)
        {
            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }

        [Theory]
        [InlineData(".user@domain.com")]
        [InlineData("user.@domain.com")]
        [InlineData("us..er@domain.com")]
        public void Create_WithMisplacedDotsInLocalPart_ShouldThrowInvalidFormat(string value)
        {
            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }

        [Theory]
        [InlineData("user@localhost")]
        [InlineData("user@.domain.com")]
        [InlineData("user@domain..com")]
        [InlineData("user@domain.com.")]
        public void Create_WithMisplacedDotsInDomain_ShouldThrowInvalidFormat(string value)
        {
            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }

        [Theory]
        [InlineData("user@-domain.com")]
        [InlineData("user@domain-.com")]
        [InlineData("user@sub.-domain.com")]
        [InlineData("user@sub.domain-.com")]
        public void Create_WithMisplacedHyphensInDomain_ShouldThrowInvalidFormat(string value)
        {
            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }

        [Theory]
        [InlineData("user@dom_ain.com")]
        [InlineData("user@dom!ain.com")]
        [InlineData("user@dom+ain.com")]
        public void Create_WithInvalidCharactersInDomain_ShouldThrowInvalidFormat(string value)
        {
            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }

        [Fact]
        public void Create_WithTooLongInnerDomainLabel_ShouldThrowInvalidFormat()
        {
            // Arrange
            var value = "user@" + new string('b', 64) + ".com";

            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }

        [Fact]
        public void Create_WithTooLongLastDomainLabel_ShouldThrowInvalidFormat()
        {
            // Arrange
            var value = "user@domain." + new string('b', 64);

            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }

        [Theory]
        [InlineData("user name@domain.com")]
        [InlineData("us\ter@domain.com")]
        [InlineData("user@domain .com")]
        [InlineData("user@domain.com other")]
        public void Create_WithInnerWhitespace_ShouldThrowInvalidFormat(string value)
        {
            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }

        [Fact]
        public void Create_WithInnerLineBreak_ShouldThrowInvalidFormat()
        {
            // Arrange
            var value = "user@domain.com\nother@domain.com";

            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }

        // Valid according to the RFC, but intentionally unsupported by this ValueObject
        [Theory]
        [InlineData("Name <user@domain.com>")]
        [InlineData("\"user\"@domain.com")]
        [InlineData("user@[192.168.0.1]")]
        [InlineData("user(comment)@domain.com")]
        public void Create_WithUnsupportedRfcSyntax_ShouldThrowInvalidFormat(string value)
        {
            // Act
            var act = () => Email.Create(value);

            // Assert
            act.Should()
                .Throw<BusinessRuleValidationException>()
                .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
        }
    }

    [Theory]
    [InlineData("josé@domain.com")]
    [InlineData("user@dómain.com")]
    [InlineData("用户@domain.com")]
    [InlineData("user@домен.com")]
    public void Create_WithNonAsciiCharacters_ShouldThrowInvalidFormat(string value)
    {
        // Act
        var act = () => Email.Create(value);

        // Assert
        act.Should()
            .Throw<BusinessRuleValidationException>()
            .Which.Error.Type.Should().Be(ErrorType.InvalidFormat);
    }

    [Theory]
    [InlineData("user@domain.com")]
    [InlineData("first.last@domain.com")]
    [InlineData("a.b.c@d.e.f.com")]
    [InlineData("user+tag@domain.com")]
    [InlineData("user_name@domain.com")]
    [InlineData("o'brien@domain.com")]
    [InlineData("user-name@sub.domain.co.uk")]
    [InlineData("a@b.co")]
    [InlineData("123@456.com")]
    [InlineData("user@domain-name.com")]
    [InlineData("user@xn--80ak6aa92e.com")]
    [InlineData("!#$%&'*+/=?^_`{|}~-@domain.com")]
    public void Create_WithValidFormat_ShouldSucceed(string value)
    {
        // Act
        var email = Email.Create(value);

        // Assert
        email.Value.Should().Be(value);
    }

    [Theory]
    [InlineData("USER@DOMAIN.COM", "user@domain.com")]
    [InlineData("User.Name@Domain.Com", "user.name@domain.com")]
    [InlineData("uSeR@dOmAiN.cOm", "user@domain.com")]
    public void Create_WithUppercase_ShouldNormalizeToLowercase(string input, string expected)
    {
        // Arrange
        // (input and expected come from InlineData)

        // Act
        var email = Email.Create(input);

        // Assert
        email.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData("  user@domain.com  ", "user@domain.com")]
    [InlineData("\tuser@domain.com\t", "user@domain.com")]
    [InlineData("\nuser@domain.com\n", "user@domain.com")]
    [InlineData("\r\nuser@domain.com\r\n", "user@domain.com")]
    [InlineData(" \t\nuser@domain.com\r\n ", "user@domain.com")]
    [InlineData("\u00A0user@domain.com\u00A0", "user@domain.com")]
    public void Create_WithSurroundingWhitespace_ShouldTrimValue(string input, string expected)
    {
        // Arrange
        // (input and expected come from InlineData)

        // Act
        var email = Email.Create(input);

        // Assert
        email.Value.Should().Be(expected);
    }

    [Fact]
    public void Create_WithPaddedAndUnpaddedValue_ShouldBeEqual()
    {
        // Arrange
        var padded = Email.Create("  user@domain.com  ");
        var plain = Email.Create("user@domain.com");

        // Act
        var areEqual = padded == plain;

        // Assert
        using var scope = new AssertionScope();
        areEqual.Should().BeTrue();
        padded.Should().Be(plain);
        padded.GetHashCode().Should().Be(plain.GetHashCode());
    }

    [Fact]
    public void Create_WithDifferentCasing_ShouldBeEqual()
    {
        // Arrange
        var upper = Email.Create("USER@DOMAIN.COM");
        var lower = Email.Create("user@domain.com");

        // Act
        var areEqual = upper == lower;

        // Assert
        using var scope = new AssertionScope();
        areEqual.Should().BeTrue();
        upper.Should().Be(lower);
        upper.GetHashCode().Should().Be(lower.GetHashCode());
    }

    [Fact]
    public void Create_ToString_ShouldReturnValue()
    {
        // Arrange
        var email = Email.Create("User@Domain.com");

        // Act
        var text = email.ToString();

        // Assert
        text.Should().Be("user@domain.com");
    }
}