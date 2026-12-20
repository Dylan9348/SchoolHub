
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace SchoolHub.Api.Extensions;

public static class JwtExtension
{
    private static string GetEnvVar(string name)
        => Environment.GetEnvironmentVariable(name)
            ?? throw new InvalidOperationException(name);

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = GetEnvVar("JWT_ISSUER"),
                    ValidAudience = GetEnvVar("JWT_AUDIENCE"),
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(GetEnvVar("JWT_SECRET"))
                    )
                };
            });

        return services;
    }
}
