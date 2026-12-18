
using System.Security.Permissions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SchoolHub.Domain.Errors;
using SchoolHub.Domain.Exceptions;

namespace SchoolHub.Api.ExceptionHandlers;

public sealed class DomainExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken
    )
    {
        if (exception is not DomainException domainException)
            return false;
        
        var (code, title) = domainException.Error.Type switch {
            ErrorType.TooLong
                or ErrorType.TooShort
                or ErrorType.InvalidFormat
                or ErrorType.InvalidCharacters
                or ErrorType.Required => (StatusCodes.Status400BadRequest, "A domain rule was violated."),
            ErrorType.AlreadyTaken => (StatusCodes.Status409Conflict, "A domain rule was violated."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error ocurred.")
        };

        var message = code is StatusCodes.Status500InternalServerError ? "Please try again later." : domainException.Message;
        
        httpContext.Response.StatusCode = code;

        var problemDetails = new ProblemDetails
        {
            Status = code,
            Title = title,
            Detail = message
        };

        problemDetails.Extensions["code"] = domainException.Error.Type.ToString();

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });
    }
}
