using FluentValidation;
using HInvoice.Common.Results;
using MediatR;

namespace BuildingBlocks.Application.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse> 
    where TResponse : Result
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var errors = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .Select(f => Error.Validation(f.PropertyName, f.ErrorMessage))
            .Distinct()
            .ToList();

        if (errors.Count != 0)
        {
            return CreateValidationResult(errors);
        }

        return await next();
    }
    
    private static TResponse CreateValidationResult(List<Error> errors)
    {
        if (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(errors);
        }

        var resultType = typeof(TResponse);
        var valueType  = resultType.GetGenericArguments()[0];

        // Call the static generic Result<TValue>.Failure(IEnumerable<Error>) overload.
        var failureMethod = typeof(Result<>)
            .MakeGenericType(valueType)
            .GetMethod(nameof(Result.Failure), [typeof(IEnumerable<Error>)])
            ?? throw new InvalidOperationException($"Could not locate Result<{valueType.Name}>.Failure(IEnumerable<Error>).");

        return (TResponse)failureMethod.Invoke(null, [errors])!;
    }
}