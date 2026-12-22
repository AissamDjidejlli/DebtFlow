
using DebtFlow.Shared.Results;
using Microsoft.AspNetCore.Diagnostics;

namespace DeptFlow.API._ُExceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IWebHostEnvironment _environment;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IWebHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception,
            "An unexpected error occurred."
        );

        httpContext.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        if (_environment.IsDevelopment())
        {
            await httpContext.Response.WriteAsJsonAsync(
                new
                {
                    Code = "INTERNAL_ERROR",
                    Message = exception.Message
                },
                cancellationToken
            );
        }
        else
        {
            await httpContext.Response.WriteAsJsonAsync(
                new Error(
                    "INTERNAL_ERROR",
                    "An unexpected error occurred."
                ),
                cancellationToken
            );
        }

        return true;
    }
}
