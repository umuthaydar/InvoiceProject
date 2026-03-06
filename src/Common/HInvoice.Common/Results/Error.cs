namespace HInvoice.Common.Results;

public enum ErrorType 
{
    none,
    Failure,
    Validation,
    NotFound,
    Unauthorized,
    Forbidden,
    Conflict,
    Unexpected,
    Unavailable
}

public record Error
(
    string Code,
    string Description,
    ErrorType Type = ErrorType.Failure
)
{
    public override string ToString() => $"{Code}: {Description}";

    public static Error None => new(string.Empty, string.Empty, ErrorType.none);

    public static Error Failure(string code, string description) => new(code, description, ErrorType.Failure);

    public static readonly Error NullValue = new(
        "Error.NullValue",
        "A null value was provided where a value was expected.",
        ErrorType.Validation);
        
    public static Error Validation(string code, string description) => new(code, description, ErrorType.Validation);

    public static Error NotFound(string code, string description) => new(code, description, ErrorType.NotFound);

    public static Error Unauthorized(string code, string description) => new(code, description, ErrorType.Unauthorized);

    public static Error Forbidden(string code, string description) => new(code, description, ErrorType.Forbidden);

    public static Error Conflict(string code, string description) => new(code, description, ErrorType.Conflict);

    public static Error Unexpected(string code, string description) => new(code, description, ErrorType.Unexpected);

    public static Error Unavailable(string code, string description) => new(code, description, ErrorType.Unavailable);
}
