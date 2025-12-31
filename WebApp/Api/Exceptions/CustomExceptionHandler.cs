using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApp.Domain.Exceptions;

namespace WebApp.Api.Exceptions;

public class CustomExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<CustomExceptionHandler> _log;

    public CustomExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<CustomExceptionHandler> log
    )
    {
        _problemDetailsService = problemDetailsService;
        _log = log;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        var problemDetails = new ProblemDetails
        {
            Status = exception switch
            {
                ValidationException => StatusCodes.Status400BadRequest,
                EntityAlreadyExistsException => StatusCodes.Status409Conflict,
                EntityNotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError,
            },
            Title = "An error occurred",
            Type = exception.GetType().Name,
            Detail = exception.Message,
        };

        _log.LogError(exception.ToString());

        return await _problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                Exception = exception,
                HttpContext = httpContext,
                ProblemDetails = problemDetails,
            }
        );
    }
}
