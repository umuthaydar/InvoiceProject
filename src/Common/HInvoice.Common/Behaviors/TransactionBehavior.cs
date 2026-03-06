using HInvoice.Common.Persistence.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using MediatR;
using Microsoft.Extensions.Logging;
using FluentValidation;
using HInvoice.Common.Results;

namespace HInvoice.Common.Behaviors;

public sealed class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TransactionBehavior<TRequest, TResponse>> _logger;
    private readonly DbContext _dbContext;
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public TransactionBehavior(
        ILogger<TransactionBehavior<TRequest, TResponse>> logger,
        IUnitOfWork unitOfWork,
        DbContext dbContext,
        IEnumerable<IValidator<TRequest>> validators)
    {
        _logger = logger;
        _unitOfWork = unitOfWork;
        _dbContext = dbContext;
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .Select(f => new Error(f.PropertyName, f.ErrorMessage))
                .ToList();

            if (failures.Count != 0)
            {
                return CreateValidationResult<TResponse>(failures);
            }
        }

        if (!IsCommand())
        {
            return await next();
        }

        var requestName = typeof(TRequest).Name;
        var strategy = _dbContext.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            try
            {
                _logger.LogDebug("[TRANSACTION] Beginning for {RequestName}", requestName);
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var response = await next();
                
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
                _logger.LogDebug("[TRANSACTION] Committed for {RequestName}", requestName);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TRANSACTION] Rolling back for {RequestName}", requestName);
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        });
    }

    private static TResponse CreateValidationResult<TResult>(List<Error> errors)
    {
        var combinedErrorMessage = string.Join(", ", errors.Select(e => e.Description));
        var validationError = new Error("Validation.Error", combinedErrorMessage);

        if (typeof(TResult).IsGenericType && typeof(TResult).GetGenericTypeDefinition() == typeof(Result<>))
        {
            var resultType = typeof(TResult).GetGenericArguments()[0];
            var failureMethod = typeof(Result<>)
                .MakeGenericType(resultType)
                .GetMethod("Failure", new[] { typeof(Error) });

            return (TResponse)failureMethod!.Invoke(null, new object[] { validationError })!;
        }

        return (TResponse)(object)Result.Failure(validationError);
    }

    private static bool IsCommand() =>
        typeof(TRequest).Name.EndsWith("Command") || 
        typeof(TRequest).GetInterfaces().Any(i => 
            i.Name.Contains("ICommand"));
}