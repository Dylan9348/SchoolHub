using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SchoolHub.Application.Interfaces;
using SchoolHub.Application.Security;
using SchoolHub.Application.Users.Commands.Login;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;
using SchoolHub.Domain.Interfaces;
using SchoolHub.Domain.Interfaces.Repositories;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Application.Tests.Users.Commands.Login;

public class LoginCommandHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);

    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IPasswordHasherService> _passwordHasherMock = new();
    private readonly Mock<ITokenService> _tokenServiceMock = new();
    private readonly Mock<ITokenRepository> _tokenRepositoryMock = new();
    private readonly Mock<ILogger<LoginCommandHandler>> _loggerMock = new();
    private readonly FakeTimeProvider _timeProvider = new(Now);
    private readonly DummyPasswordHash _dummyPasswordHash;
    private readonly LoginCommandHandler _sut;

    public LoginCommandHandlerTests()
    {
        _passwordHasherMock
            .Setup(x => x.Hash(It.IsAny<string>()))
            .Returns(PasswordHash.Create("HASHHHHHHHHH"));
        _dummyPasswordHash = new DummyPasswordHash(_passwordHasherMock.Object);
        _sut = new(
            _loggerMock.Object,
            _userRepositoryMock.Object,
            _passwordHasherMock.Object,
            _tokenServiceMock.Object,
            _tokenRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _timeProvider,
            _dummyPasswordHash
        );
    }

    private static SchoolHubUser CreateValidUser() =>
        new(
            Username.Create("Twilight"),
            PasswordHash.Create("HASHHHHHHHHH"),
            Email.Create("twilight@ponyville.town")
        );

    [Fact]
    public async Task Handle_WithEmailIdentity_ShouldReturnTokensAndPersistLogin()
    {
        // Arrange
        var user = CreateValidUser();
        var password = "I_Love_Crazy_123";
        var jwt = "jwt-token";
        var refreshTokenValue = "refresh-token";
        var refreshToken = RefreshToken.Create(user.Id, "HASHED_REFRESH_TOKEN", Now.UtcDateTime);

        _userRepositoryMock
            .Setup(x => x.GetSchoolHubUserAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock.Setup(x => x.Verify(password, user.PasswordHash)).Returns(true);

        _tokenServiceMock.Setup(x => x.GenerateJwt(user)).Returns(jwt);
        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken(user))
            .Returns((refreshToken, refreshTokenValue));

        var command = new LoginCommand(user.Email.Value, password);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        using (new AssertionScope())
        {
            result.Jwt.Should().Be(jwt);
            result.RefreshToken.Should().Be(refreshTokenValue);
        }

        _userRepositoryMock.Verify(
            x =>
                x.GetSchoolHubUserAsync(
                    It.Is<Email>(e => e == user.Email),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        _passwordHasherMock.Verify(x => x.Verify(password, user.PasswordHash), Times.Once);
        _tokenServiceMock.Verify(x => x.GenerateJwt(user), Times.Once);
        _tokenServiceMock.Verify(x => x.GenerateRefreshToken(user), Times.Once);
        _tokenRepositoryMock.Verify(x => x.AddRefreshToken(refreshToken), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithUsernameIdentity_ShouldLookUpByUsernameAndReturnTokens()
    {
        // Arrange
        var user = CreateValidUser();
        var password = "I_Love_Crazy_123";
        var jwt = "jwt-token";
        var refreshTokenValue = "refresh-token";
        var refreshToken = RefreshToken.Create(user.Id, "HASHED_REFRESH_TOKEN", Now.UtcDateTime);

        _userRepositoryMock
            .Setup(x => x.GetSchoolHubUserAsync(It.IsAny<Username>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock.Setup(x => x.Verify(password, user.PasswordHash)).Returns(true);

        _tokenServiceMock.Setup(x => x.GenerateJwt(user)).Returns(jwt);
        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken(user))
            .Returns((refreshToken, refreshTokenValue));

        var command = new LoginCommand(user.Username.Value, password);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        using (new AssertionScope())
        {
            result.Jwt.Should().Be(jwt);
            result.RefreshToken.Should().Be(refreshTokenValue);
        }

        _userRepositoryMock.Verify(
            x =>
                x.GetSchoolHubUserAsync(
                    It.Is<Username>(u => u == user.Username),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        _userRepositoryMock.Verify(
            x => x.GetSchoolHubUserAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
        _passwordHasherMock.Verify(x => x.Verify(password, user.PasswordHash), Times.Once);
        _tokenRepositoryMock.Verify(x => x.AddRefreshToken(refreshToken), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("user@")]
    [InlineData("abc")]
    public async Task Handle_WithInvalidIdentity_ShouldThrowInvalidCredentials(string identity)
    {
        // Arrange
        var command = new LoginCommand(identity, "I_Love_Crazy_123");

        // Act
        var act = async () => await _sut.Handle(command, CancellationToken.None);

        // Assert
        var assertion = await act.Should().ThrowExactlyAsync<DomainException>();

        var error = assertion.Which.Error;

        using (new AssertionScope())
        {
            error.Type.Should().Be(ErrorType.InvalidCredentials);
            error.Field.Should().BeNull();
        }

        _userRepositoryMock.Verify(
            x => x.GetSchoolHubUserAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
        _userRepositoryMock.Verify(
            x => x.GetSchoolHubUserAsync(It.IsAny<Username>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithNonExistingUser_ShouldThrowInvalidCredentials()
    {
        // Arrange
        _userRepositoryMock
            .Setup(x => x.GetSchoolHubUserAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SchoolHubUser?)null);

        var command = new LoginCommand("nobody@ponyville.town", "I_Love_Crazy_123");

        // Act
        var act = async () => await _sut.Handle(command, CancellationToken.None);

        // Assert
        var assertion = await act.Should().ThrowExactlyAsync<DomainException>();

        var error = assertion.Which.Error;

        using (new AssertionScope())
        {
            error.Type.Should().Be(ErrorType.InvalidCredentials);
            error.Field.Should().BeNull();
        }

        _passwordHasherMock.Verify(
            x => x.Verify(It.IsAny<string>(), _dummyPasswordHash.Value),
            Times.Once
        );
        _tokenServiceMock.Verify(x => x.GenerateJwt(It.IsAny<SchoolHubUser>()), Times.Never);
        _tokenServiceMock.Verify(
            x => x.GenerateRefreshToken(It.IsAny<SchoolHubUser>()),
            Times.Never
        );
        _tokenRepositoryMock.Verify(x => x.AddRefreshToken(It.IsAny<RefreshToken>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithWrongPassword_ShouldThrowInvalidCredentials()
    {
        // Arrange
        var user = CreateValidUser();
        var password = "Wrong_Password_123";

        _userRepositoryMock
            .Setup(x => x.GetSchoolHubUserAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock.Setup(x => x.Verify(password, user.PasswordHash)).Returns(false);

        var command = new LoginCommand(user.Email.Value, password);

        // Act
        var act = async () => await _sut.Handle(command, CancellationToken.None);

        // Assert
        var assertion = await act.Should().ThrowExactlyAsync<DomainException>();

        var error = assertion.Which.Error;

        using (new AssertionScope())
        {
            error.Type.Should().Be(ErrorType.InvalidCredentials);
            error.Field.Should().BeNull();
        }

        _passwordHasherMock.Verify(x => x.Verify(password, user.PasswordHash), Times.Once);
        _tokenServiceMock.Verify(x => x.GenerateJwt(It.IsAny<SchoolHubUser>()), Times.Never);
        _tokenServiceMock.Verify(
            x => x.GenerateRefreshToken(It.IsAny<SchoolHubUser>()),
            Times.Never
        );
        _tokenRepositoryMock.Verify(x => x.AddRefreshToken(It.IsAny<RefreshToken>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ShouldRecordLoginWithCurrentUtcTime()
    {
        // Arrange
        var user = CreateValidUser();
        var password = "I_Love_Crazy_123";

        _userRepositoryMock
            .Setup(x => x.GetSchoolHubUserAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock.Setup(x => x.Verify(password, user.PasswordHash)).Returns(true);

        _tokenServiceMock.Setup(x => x.GenerateJwt(user)).Returns("jwt-token");
        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken(user))
            .Returns(
                (RefreshToken.Create(user.Id, "HASHED_REFRESH_TOKEN", Now.UtcDateTime), "refresh-token")
            );

        var command = new LoginCommand(user.Email.Value, password);

        // Act
        await _sut.Handle(command, CancellationToken.None);

        // Assert
        user.LastLoginAt.Should().Be(Now.UtcDateTime);
    }
}
