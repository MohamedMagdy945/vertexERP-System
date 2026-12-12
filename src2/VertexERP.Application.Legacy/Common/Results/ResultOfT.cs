namespace VertexERP.Application.Common.Results;

/// <summary>Outcome of an operation that returns <typeparamref name="T"/> on success.</summary>
public class Result<T> : Result
{
    public T? Value { get; protected init; }

    protected Result()
    {
    }

    public static Result<T> Success(T value) => new() { Value = value };

    public static Result<T> Created(T value) => new() { Value = value };

    public static Result<T> Failure(Error error) => new() { Error = error };

    public static new Result<T> Failure(string message = "The request could not be processed.", params string[] errors)
        => Failure(Create(ErrorType.Failure, Join(message, errors)));

    public static new Result<T> BadRequest(string message = "The request is invalid.", params string[] errors)
        => Failure(Create(ErrorType.BadRequest, Join(message, errors)));

    public static new Result<T> ValidationFailed(IReadOnlyList<string> errors)
        => Failure(Create(ErrorType.ValidationFailed, string.Join("; ", errors)));

    public static new Result<T> NotFound(string message = "The requested resource was not found.") => Failure(Create(ErrorType.NotFound, message));
    public static new Result<T> Conflict(string message = "The request conflicts with the current state of the resource.") => Failure(Create(ErrorType.AlreadyExists, message));
    public static new Result<T> Unauthorized(string message = "Authentication is required.") => Failure(Create(ErrorType.Unauthorized, message));
    public static new Result<T> Forbidden(string message = "You do not have permission to perform this action.") => Failure(Create(ErrorType.Forbidden, message));
    public static new Result<T> Unprocessable(string message = "The request could not be processed due to semantic errors.", params string[] errors)
        => Failure(Create(ErrorType.Unprocessable, Join(message, errors)));
    public static new Result<T> TooManyRequests(string message = "Rate limit exceeded. Please try again later.") => Failure(Create(ErrorType.TooManyRequests, message));
}
