
using SchoolHub.Domain.ValueObjects;
using SchoolHub.Domain.Errors;
using AwesomeAssertions;
using AwesomeAssertions.Execution;

namespace SchoolHub.Domain.Tests.ValueObjects;

public class UsernameTests
{
    public static TheoryData<string> TooShortValues()
    {
        var data = new TheoryData<string>();

        for (var length = 1; length < Username.MinLength; length++)
        {
            data.Add(new string('a', length));
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(TooShortValues))]
    public void TryCreate_WithTooShortValue_ReturnsFalseAndTooShortError(string value)
    {
        var isValid = Username.TryCreate(value, out var username, out var error);

        using (new AssertionScope())
        {
            isValid.Should().BeFalse();
            username.Should().BeNull();

            error.Should().NotBeNull();
            error.Type.Should().Be(ErrorType.TooShort);
        }
    }

    [Fact]
    public void TryCreate_WithMinimumLength_ReturnsTrue()
    {
        var value = new string('a', Username.MinLength);

        var isValid = Username.TryCreate(value, out var username, out var error);

        using (new AssertionScope())
        {
            isValid.Should().BeTrue();
            error.Should().BeNull();

            username.Should().NotBeNull();
            username.Value.Should().Be(value);
        }
    }
}
