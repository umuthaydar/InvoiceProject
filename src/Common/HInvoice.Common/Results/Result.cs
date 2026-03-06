namespace HInvoice.Common.Results;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }
    public IReadOnlyCollection<Error> Errors { get; }

    protected Result(bool isSuccess, Error error, IEnumerable<Error>? errors = null)
    {
        if (isSuccess && error != Error.None || !isSuccess && error == Error.None)
            throw new ArgumentException("Invalid error for result state", nameof(error));

        IsSuccess = isSuccess;
        Error = error;
        Errors = errors?.ToList().AsReadOnly() ?? new List<Error>().AsReadOnly();
    }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);
    
    public static Result Failure(IEnumerable<Error> errors) => 
        new(false, Error.Validation("General.Validation", "One or more validation errors occurred."), errors);

    public static Result<TValue> Success<TValue>(TValue value) => Result<TValue>.Success(value);
    public static Result<TValue> Failure<TValue>(Error error) => Result<TValue>.Failure(error);
    
    public static Result<TValue> Failure<TValue>(IEnumerable<Error> errors) => 
        Result<TValue>.Failure(errors);
}

public class Result<TValue> : Result
{
    private readonly TValue? _value;

    public TValue Value => IsSuccess 
        ? _value! 
        : throw new InvalidOperationException("Failure result has no value.");

    protected Result(bool isSuccess, Error error, TValue value, IEnumerable<Error>? errors = null) 
        : base(isSuccess, error, errors)
    {
        _value = value;
    }

    public static Result<TValue> Success(TValue value) => new(true, Error.None, value);
    public static new Result<TValue> Failure(Error error) => new(false, error, default!);
    
    public static new Result<TValue> Failure(IEnumerable<Error> errors) => 
        new(false, Error.Validation("General.Validation", "One or more validation errors occurred."), default!, errors);
}