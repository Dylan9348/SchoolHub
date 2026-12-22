using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SchoolHub.Application.Behaviors;
using SchoolHub.Application.Security;

namespace SchoolHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(AssemblyReference.Assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(AssemblyReference.Assembly);

        services.AddSingleton<DummyPasswordHash>();

        return services;
    }
}
