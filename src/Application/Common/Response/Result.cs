namespace top.carservices.Application.Common.Response;

/// <summary>
/// Non-generic operation result carrying success/failure state, messages, errors and optional HTTP status code.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public IReadOnlyList<string>? Errors { get; }

    public string? Message { get; }

    /// <summary>
    /// Optional status code to help mapping to HTTP responses (e.g., 200, 400, 404, 500).
    /// </summary>
    public int? StatusCode { get; }

    protected internal Result(bool isSuccess, IEnumerable<string>? errors = null, string? message = null, int? statusCode = null)
    {
        IsSuccess = isSuccess;
        Errors = errors?.ToList().AsReadOnly();
        Message = message;
        StatusCode = statusCode;
    }

    public static Result Success(string? message = null, int? statusCode = 200)
        => new Result(true, null, message, statusCode);

    public static Result Failure(string error, int? statusCode = 400)
        => new Result(false, new[] { error }, null, statusCode);

    public static Result Failure(IEnumerable<string> errors, int? statusCode = 400)
        => new Result(false, errors, null, statusCode);

    public static Result FromException(Exception ex, int? statusCode = 500)
        => new Result(false, new[] { ex.Message }, ex.Message, statusCode);
}

/// <summary>
/// Generic operation result containing a value on success.
/// </summary>
public sealed class Result<T> : Result
{
    public T? Value { get; }

    private Result(T? value, bool isSuccess, IEnumerable<string>? errors = null, string? message = null, int? statusCode = null)
        : base(isSuccess, errors, message, statusCode)
    {
        Value = value;
    }

    public static Result<T> Success(T value, string? message = null, int? statusCode = 200)
        => new Result<T>(value, true, null, message, statusCode);

    public new static Result<T> Failure(string error, int? statusCode = 400)
        => new Result<T>(default, false, new[] { error }, null, statusCode);

    public new static Result<T> Failure(IEnumerable<string> errors, int? statusCode = 400)
        => new Result<T>(default, false, errors, null, statusCode);

    public new static Result<T> FromException(Exception ex, int? statusCode = 500)
        => new Result<T>(default, false, new[] { ex.Message }, ex.Message, statusCode);

    /// <summary>
    /// Maps the inner value to another using <paramref name="map"/> if successful; otherwise propagates failure.
    /// </summary>
    public Result<U> Map<U>(Func<T, U> map)
    {
        if (IsFailure) return Result<U>.Failure(Errors ?? Array.Empty<string>(), StatusCode);
        return Result<U>.Success(map(Value!));
    }
}
