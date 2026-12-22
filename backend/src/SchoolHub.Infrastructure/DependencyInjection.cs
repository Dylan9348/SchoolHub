using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<PostgresOptions>()
            .BindConfiguration(PostgresOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var postgres = configuration.GetSection(PostgresOptions.SectionName).Get<PostgresOptions>()
            ?? throw new InvalidOperationException("Missing postgres configuration section.");

        services.AddDbContext<AppDbContext>(options =>
        {
            options
                .UseNpgsql(
                    $"Host={postgres.Host};Port={postgres.Port};Username={postgres.Username};Database={postgres.Database};password={postgres.Password}",
                    npgsql =>
                    {
                        npgsql.MigrationsAssembly(AssemblyReference.Assembly.FullName);
                    }
                )
                .UseSnakeCaseNamingConvention();
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IPasswordHasherService, PasswordHasherService>();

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
