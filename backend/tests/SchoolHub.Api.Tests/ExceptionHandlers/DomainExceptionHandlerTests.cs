
using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Microsoft.AspNetCore.Http;
using Moq;
using SchoolHub.Api.ExceptionHandlers;
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;

namespace SchoolHub.Api.Tests.ExceptionHandlers;

public class DomainExceptionHandlerTests
{
    private readonly DomainExceptionHandler _sut;

    public DomainExceptionHandlerTests()
    {
        var problemDetailsServiceMock = new Mock<IProblemDetailsService>();
        problemDetailsServiceMock
            .Setup(x => x.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
            .ReturnsAsync(true);

        _sut = new(problemDetailsServiceMock.Object);
    }

    [Fact]
    public async Task TryHandleAsync_WithTooShortError_ResponseCodeShouldBe400BadRequest()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        var exception = new DomainException(DomainError.TooShort("Username", 10));
    
        // Act
        var result = await _sut.TryHandleAsync(httpContext, exception, CancellationToken.None);

        // Assert
        using var scope = new AssertionScope();
        result.Should().BeTrue();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task TryHandleAsync_WithNoDomainException_ShouldReturnFalse()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        var exception = new Exception();

        // Act
        var result = await _sut.TryHandleAsync(httpContext, exception, CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task TryHandleAsync_WithChildOfDomainExceptionAndRequiredError_ResponseCodeShouldBe400BadRequest()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        var exception = new BusinessRuleValidationException(DomainError.Required("Username"));

        // Act
        var result = await _sut.TryHandleAsync(httpContext, exception, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }
}
