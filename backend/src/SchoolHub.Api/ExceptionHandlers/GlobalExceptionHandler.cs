using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SchoolHub.Api.ExceptionHandlers;

public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger
) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        if (logger.IsEnabled(LogLevel.Error))
            logger.LogError(
                exception,
                "An unexpected error ocurred: {ExceptionMessage}",
                exception.Message
            );

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var problemDetails = new ProblemDetails
        {
            Title = "An unexpected error ocurred",
            Detail = "Please try again later.",
            Status = StatusCodes.Status500InternalServerError,
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                ProblemDetails = problemDetails,
                HttpContext = httpContext,
                Exception = exception,
            }
        );
    }
}
