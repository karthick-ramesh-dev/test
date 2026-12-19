using Employee.Application.Employees;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Api.Exceptions;

public sealed class EmployeeExceptionHandler(
    ILogger<EmployeeExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not EmployeeEmailAlreadyExistsException)
        {
            return false;
        }

        logger.LogWarning(exception, "Rejected an employee request because the email is already in use.");

        const int statusCode = StatusCodes.Status409Conflict;
        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = statusCode,
                Title = "Email already exists",
                Detail = "An employee with this email address already exists.",
                Instance = httpContext.Request.Path
            },
            cancellationToken);

        return true;
    }
}
