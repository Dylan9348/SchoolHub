
using SchoolHub.Api.ExceptionHandlers;

namespace SchoolHub.Api.Extensions;

public static class ExceptionHandlersExtension
{
    public static IServiceCollection AddExceptionHandlers(this IServiceCollection services)
    {
        services.AddExceptionHandler<DomainExceptionHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        return services;
    }
}
