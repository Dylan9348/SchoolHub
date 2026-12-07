using SchoolHub.Domain.ValueObjects;
using SchoolHub.Domain.Errors;
using AwesomeAssertions;
using SchoolHub.Domain.Exceptions;

namespace SchoolHub.Domain.Tests.ValueObjects;

public class PasswordHashTests
{
    [Theory]
    [InlineData(null)]
    [InlineData(new byte[] { })]
    public void Create_WithMissingValue_ShouldThrowRequired(byte[]? value)
    {
        // Act
        var act = () => PasswordHash.Create(value);

        // Assert
        act.Should()
            .Throw<BusinessRuleValidationException>()
            .Which.Error.Type.Should().Be(ErrorType.Required);
    }

    [Theory]
    [InlineData(new byte[] { 0x01, 0x02, 0x03, 0x04 })]
    [InlineData(new byte[] { 0xFF, 0x00, 0x7A, 0x10 })]
    [InlineData(new byte[] { 0xDE, 0xAD, 0xBE, 0xEF })]
    public void Create_WithValidHash_ShouldSucceed(byte[] value)
    {
        // Act
        var passwordHash = PasswordHash.Create(value);

        // Assert
        passwordHash.Hash.Should().Equal(value);
    }
}
