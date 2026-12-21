using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SchoolHub.Application.Interfaces;
using SchoolHub.Domain.Interfaces;
using SchoolHub.Domain.Interfaces.Repositories;
using SchoolHub.Infrastructure.Options;
using SchoolHub.Infrastructure.Persistence;
using SchoolHub.Infrastructure.Persistence.Repositories;
using SchoolHub.Infrastructure.Services;

namespace SchoolHub.Infrastructure;

public static class DependencyInjection
{
    private static string GetPostgresEnvVar(string name)
    {
        var varName = "POSTGRES_" + name;
        return Environment.GetEnvironmentVariable(varName)
            ?? throw new ArgumentNullException(varName);
    }

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        var host = GetPostgresEnvVar("HOST");
        var port = GetPostgresEnvVar("PORT");
        var username = GetPostgresEnvVar("USERNAME");
        var database = GetPostgresEnvVar("DATABASE");
        var password = GetPostgresEnvVar("PASSWORD");

        services.AddDbContext<AppDbContext>(options =>
        {
            options
                .UseNpgsql(
                    $"Host={host};Port={port};Username={username};Database={database};password={password}",
                    npgsql =>
                    {
                        npgsql.MigrationsAssembly(AssemblyReference.Assembly.FullName);
                    }
                )
                .UseSnakeCaseNamingConvention();
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IPasswordHasherService, PasswordHasherService>();

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<ITokenRepository, TokenRepository>();

        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart(); 

        return services;
    }
}
