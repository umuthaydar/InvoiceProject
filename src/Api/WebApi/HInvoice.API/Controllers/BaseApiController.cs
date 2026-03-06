using HInvoice.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HInvoice.API.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    private ISender? _sender;
    protected ISender Sender => _sender ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    protected IActionResult HandleResult(Result result) =>
        result.IsSuccess ? NoContent() : MapError(result.Error, result.Errors);

    protected IActionResult HandleResult<TValue>(Result<TValue> result) =>
        result.IsSuccess ? Ok(result.Value) : MapError(result.Error, result.Errors);

    protected IActionResult HandleCreated<TValue>(
        Result<TValue> result,
        string routeName,
        object? routeValues = null)
    {
        if (result.IsSuccess)
            return CreatedAtRoute(routeName, routeValues, result.Value);

        return MapError(result.Error, result.Errors);
    }

    private IActionResult MapError(Error error, IReadOnlyCollection<Error> errors) =>
        error.Type switch
        {
            ErrorType.Validation   => UnprocessableEntity(BuildValidationProblem(error, errors)),
            ErrorType.NotFound     => NotFound(ProblemFor(error)),
            ErrorType.Unauthorized => Unauthorized(ProblemFor(error)),
            ErrorType.Forbidden    => StatusCode(StatusCodes.Status403Forbidden, ProblemFor(error)),
            ErrorType.Conflict     => Conflict(ProblemFor(error)),
            ErrorType.Unavailable  => StatusCode(StatusCodes.Status503ServiceUnavailable, ProblemFor(error)),
            _                      => BadRequest(ProblemFor(error))
        };

    private static ValidationProblemDetails BuildValidationProblem(Error singleError, IReadOnlyCollection<Error> errors)
    {
        var details = new ValidationProblemDetails();
        
        var errorList = (errors is null || errors.Count == 0) ? [singleError] : errors;

        foreach (var e in errorList)
        {
            if (details.Errors.TryGetValue(e.Code, out var value))
                details.Errors[e.Code] = [.. value, e.Description];
            else
                details.Errors[e.Code] = [e.Description];
        }

        return details;
    }

    private static ProblemDetails ProblemFor(Error error) => new()
    {
        Title = error.Code,
        Detail = error.Description,
        Status = null
    };
}
