using AwesomeAssertions;
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Domain.Tests.ValueObjects;

public class PasswordHashTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("        ")]
    public void Create_WithMissingValue_ShouldThrowRequired(string? value)
    {
        // Act
        var act = () => PasswordHash.Create(value);

        // Assert
        act.Should()
            .Throw<BusinessRuleValidationException>()
            .Which.Error.Type.Should()
            .Be(ErrorType.Required);
    }

    [Theory]
    [InlineData("AQAAAAIAAYagAAAAEExampleHashValue==")]
    [InlineData("$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW")]
    [InlineData("$argon2id$v=19$m=65536,t=3,p=4$c29tZXNhbHQ$examplehashvalue")]
    public void Create_WithValidHash_ShouldSucceed(string value)
    {
        // Act
        var passwordHash = PasswordHash.Create(value);

        // Assert
        passwordHash.Value.Should().Be(value);
    }
}
