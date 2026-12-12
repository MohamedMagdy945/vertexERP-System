using System.Text.Json.Serialization;

namespace VertexERP.Application.Common.Results;

/// <summary>Outcome of an operation that returns no data.</summary>
public class Result
{
    public Error? Error { get; protected init; }

    public bool IsSuccess => Error is null;

    [JsonIgnore]
    public bool IsFailure => !IsSuccess;

    protected Result()
    {
    }

    public static Result Success() => new();

    public static Result Failure(Error error) => new() { Error = error };

    public static Result Failure(string message = "The request could not be processed.", params string[] errors)
        => Failure(Create(ErrorType.Failure, Join(message, errors)));

    public static Result BadRequest(string message = "The request is invalid.", params string[] errors)
        => Failure(Create(ErrorType.BadRequest, Join(message, errors)));

    public static Result ValidationFailed(IReadOnlyList<string> errors)
        => Failure(Create(ErrorType.ValidationFailed, string.Join("; ", errors)));

    public static Result NotFound(string message = "The requested resource was not found.") => Failure(Create(ErrorType.NotFound, message));
    public static Result Conflict(string message = "The request conflicts with the current state of the resource.") => Failure(Create(ErrorType.AlreadyExists, message));
    public static Result Unauthorized(string message = "Authentication is required.") => Failure(Create(ErrorType.Unauthorized, message));
    public static Result Forbidden(string message = "You do not have permission to perform this action.") => Failure(Create(ErrorType.Forbidden, message));
    public static Result Unprocessable(string message = "The request could not be processed due to semantic errors.", params string[] errors)
        => Failure(Create(ErrorType.Unprocessable, Join(message, errors)));
    public static Result TooManyRequests(string message = "Rate limit exceeded. Please try again later.") => Failure(Create(ErrorType.TooManyRequests, message));

    protected static Error Create(ErrorType type, string description)
        => new($"General.{type}", description, type);

    protected static string Join(string message, string[] errors)
        => errors.Length == 0 ? message : $"{message} {string.Join("; ", errors)}";
}
