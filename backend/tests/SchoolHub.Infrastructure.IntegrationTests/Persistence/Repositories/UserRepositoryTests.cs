
using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.ValueObjects;
using SchoolHub.Infrastructure.IntegrationTests.Fixtures;
using SchoolHub.Infrastructure.Persistence;
using SchoolHub.Infrastructure.Persistence.Repositories;

namespace SchoolHub.Infrastructure.IntegrationTests.Persistence.Repositories;

public class UserRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;
    private readonly AppDbContext _context;
    private readonly UserRepository _sut;

    public UserRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;

        _context = _fixture.CreateContext();
        
        _sut = new(_context);
    }

    private static SchoolHubUser CreateValidUser()
    {
        var username = Username.Create("UsernameLol10");
        var passwordHash = PasswordHash.Create("HASHHHHHHHHH");
        var email = Email.Create("user@email.com");

        var user = new SchoolHubUser(username, passwordHash, email);

        return user;
    }

    [Fact]
    public async Task Add_WithAValidUser_ShouldPersistOnTheDatabase()
    {
        // Arrange
        var user = CreateValidUser();

        // Act
        _sut.Add(user);
        
        await _context.SaveChangesAsync();

        // Assert
        await using var assertContext = _fixture.CreateContext();
        var saved = await assertContext.Users.FindAsync(user.Id);

        saved.Should().NotBeNull();
        saved.Email.Should().Be(user.Email);
    }
}
