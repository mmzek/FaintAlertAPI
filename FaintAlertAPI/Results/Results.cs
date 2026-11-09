namespace FaintAlertAPI.Results;

/// <summary>
/// Domain error returned by services instead of throwing; Code decides the HTTP status in BaseController.
/// </summary>
public readonly record struct Error(string Code, string Message)
{
    public const string NotFoundCode = "NotFoundError";
    public const string BadRequestCode = "BadRequestError";
    public const string ConflictCode = "ConflictError";

    public static readonly Error None = new(string.Empty, string.Empty);
    public bool IsNone => string.IsNullOrWhiteSpace(Code);

    public static Error NotFound(string message) => new(NotFoundCode, message);
    public static Error BadRequest(string message) => new(BadRequestCode, message);
    public static Error Conflict(string message) => new(ConflictCode, message);
}

/// <summary>
/// Outcome of an operation without a value.
/// </summary>
public readonly record struct Result
{
    public bool IsSuccess { get; }
    public Error Error { get; }
    private Result(bool isSuccess, Error error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }
    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);
}

/// <summary>
/// Outcome of an operation: either a value or an <see cref="Error"/>.
/// </summary>
public readonly record struct Result<T>
{
    public bool IsSuccess { get; }
    public T Value { get; }
    public Error Error { get; }
    private Result(bool isSuccess, T value, Error error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }
    public static Result<T> Success(T value) => new(true, value, Error.None);
    public static Result<T> Failure(Error error) => new(false, default!, error);
}

/// <summary>
/// Value returned by an idempotent create: IsNew is false when the same request was already processed.
/// </summary>
public sealed record CreateOutcome<T>(T Item, bool IsNew);
