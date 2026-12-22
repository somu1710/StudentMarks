using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace StudentMarks.Api;

// Catches every error that no other code caught.
// The user gets a clear message. The full error
// goes to the log.
public class GlobalExceptionHandler
    : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler>
        _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception,
            "Error in {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        var problem = new ProblemDetails();

        if (exception is SqlException)
        {
            problem.Status = 503;
            problem.Detail =
                "The database has a problem. Check "
                + "that SQL Server is running and "
                + "Setup.sql was run.";
        }
        else
        {
            problem.Status = 500;
            problem.Detail =
                "Something went wrong. Try again.";
        }

        // Only on your own computer. In production
        // this text could help an attacker.
        if (_environment.IsDevelopment())
        {
            problem.Detail = problem.Detail
                + " Error: " + exception.Message;
        }

        context.Response.StatusCode =
            problem.Status.Value;

        await context.Response.WriteAsJsonAsync(
            problem, cancellationToken);

        // true: the error is handled.
        return true;
    }
}
