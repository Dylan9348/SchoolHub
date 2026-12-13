
using AwesomeAssertions;
using AwesomeAssertions.Execution;
using Moq;
using SchoolHub.Application.Interfaces;
using SchoolHub.Application.Users.Commands.CreateUser;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;
using SchoolHub.Domain.Interfaces;
using SchoolHub.Domain.Interfaces.Repositories;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Application.Tests.Users.Commands.CreateUser;

public class CreateUserCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IPasswordHasherService> _passwordHasherMock = new();
    private readonly CreateUserCommandHandler _sut;

    public CreateUserCommandHandlerTests()
    {
        _sut = new (
            _passwordHasherMock.Object,
            _userRepositoryMock.Object,
            _unitOfWorkMock.Object
        );

        _userRepositoryMock
            .Setup(x => x.ExistsAsync(It.IsAny<Email>()))
            .ReturnsAsync(false);
        
        _userRepositoryMock
            .Setup(x => x.ExistsAsync(It.IsAny<Username>()))
            .ReturnsAsync(false);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldPersistAndReturnUser()
    {
        // Arrange
        var username = "Twilight";
        var password = "I_Love_Crazy_123";
        var email = "twilight@ponyville.town";
        var passwordHashed = "idk this should be a hash or something";

        _passwordHasherMock
            .Setup(x => x.Hash(password))
            .Returns(PasswordHash.Create(passwordHashed));

        var command = new CreateUserCommand(username, password, email);

        // Act
        var user = await _sut.Handle(command);

        // Assert
        using (new AssertionScope())
        {
            user.Should().NotBeNull();

            user.Username.Value.Should().Be(username);
            user.Email.Value.Should().Be(email);
            user.PasswordHash.Value.Should().Be(passwordHashed);
        }

        _passwordHasherMock.Verify(
            x => x.Hash(password),
            Times.Once
        );

        _userRepositoryMock.Verify(
            x => x.Add(It.IsAny<SchoolHubUser>()),
            Times.Once
        );

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithUsernameTaken_ShouldThrowAlreadyTaken()
    {
        // Arrange
        _userRepositoryMock
            .Setup(x => x.ExistsAsync(It.IsAny<Username>()))
            .ReturnsAsync(true);

        var command = new CreateUserCommand("ThisIsAnUsername", "ThisIsAPassword00", "this@is-an.email");

        // Act
        var act = async () => await _sut.Handle(command);

        // Assert
        var assertion = await act.Should()
            .ThrowAsync<BusinessRuleValidationException>();
        
        var error = assertion.Which.Error;
        error.Type.Should().Be(ErrorType.AlreadyTaken);
        error.Field.Should().Be(nameof(Username));

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Handle_WithEmailTaken_ShouldThrowAlreadyTaken()
    {
        // Arrange
        _userRepositoryMock
            .Setup(x => x.ExistsAsync(It.IsAny<Email>()))
            .ReturnsAsync(true);

        var command = new CreateUserCommand("ThisIsAnUsername", "ThisIsAPassword00", "this@is-an.email");

        // Act
        var act = async () => await _sut.Handle(command);

        // Assert
        var assertion = await act.Should()
            .ThrowAsync<BusinessRuleValidationException>();
        
        var error = assertion.Which.Error;
        error.Type.Should().Be(ErrorType.AlreadyTaken);
        error.Field.Should().Be(nameof(Email));

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Theory]
    [InlineData("AshleyR67", "Im Bored 11", "ashley@@gmail.com")]
    [InlineData("Trixie", "Lulamoon2", "trixie@ppp")]
    [InlineData("", "gawda!2A", "aowionvcq@wavfawd.fgej")]
    public async Task Handle_WithInvalidData_ShouldNotPersist(string username, string password, string email)
    {
        // Arrange
        _passwordHasherMock
            .Setup(x => x.Hash(It.IsAny<string>()))
            .Returns(PasswordHash.Create("Ashley I love you"));
        
        var command = new CreateUserCommand(username, password, email);

        // Act
        var act = async () => await _sut.Handle(command);

        // Assert
        await act.Should().ThrowAsync<BusinessRuleValidationException>();

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never
        );
    }
}
