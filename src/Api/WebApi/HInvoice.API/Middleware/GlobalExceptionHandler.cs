using HInvoice.Common.Results;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace HInvoice.API.Middleware;

internal sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);

        var (statusCode, title) = MapException(exception);

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = _env.IsDevelopment() ? exception.Message : "Bir hata oluştu.",
            Instance = httpContext.Request.Path
        };

        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (exception is FluentValidation.ValidationException validationEx)
        {
            problem.Extensions["errors"] = validationEx.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());
            
            problem.Status = StatusCodes.Status422UnprocessableEntity;
        }

        httpContext.Response.StatusCode = problem.Status.Value;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }

    private static (int StatusCode, string Title) MapException(Exception ex) =>
        ex switch
        {
            OperationCanceledException => (499, "Request Cancelled"),
            FluentValidation.ValidationException => (422, "Validation Error"),
            UnauthorizedAccessException => (401, "Unauthorized"),
            KeyNotFoundException => (404, "Not Found"),
            InvalidOperationException => (409, "Conflict"),
            _ => (500, "Server Error")
        };
}

public static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result)
    {
        if (result.IsSuccess) return Results.NoContent();

        return result.Error.Type switch
        {
            ErrorType.Validation => Results.ValidationProblem(
                errors: result.Errors.ToDictionary(
                    e => e.Code,
                    e => new[] { e.Description }),
                statusCode: StatusCodes.Status422UnprocessableEntity),

            ErrorType.NotFound => Results.Problem(
                title: "Not Found",
                detail: result.Error.Description,
                statusCode: StatusCodes.Status404NotFound),

             ErrorType.Unauthorized =>
                Results.Problem(
                    title: "Unauthorized",
                    detail: result.Error.Description,
                    statusCode: StatusCodes.Status401Unauthorized),

            ErrorType.Forbidden =>
                Results.Problem(
                    title: "Forbidden",
                    detail: result.Error.Description,
                    statusCode: StatusCodes.Status403Forbidden),

            ErrorType.Conflict =>
                Results.Problem(
                    title: "Conflict",
                    detail: result.Error.Description,
                    statusCode: StatusCodes.Status409Conflict),

            ErrorType.Unavailable =>
                Results.Problem(
                    title: "Service Unavailable",
                    detail: result.Error.Description,
                    statusCode: StatusCodes.Status503ServiceUnavailable),

            _ => Results.BadRequest(result.Error.Description)
        };
    }
}
