namespace VertexERP.Application.Common.Results;

public sealed class Result<T> : IResult<Result<T>>
{
    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public T? Value { get; }

    public IReadOnlyCollection<Error> Errors { get; }

    private Result(
        bool isSuccess,
        T? value,
        IReadOnlyCollection<Error> errors)
    {
        IsSuccess = isSuccess;
        Value = value;
        Errors = errors;
    }

    public static Result<T> Success(T value)
        => new(true, value, []);

    public static Result<T> Failure(Error error)
        => Failure([error]);

    public static Result<T> Failure(
        IReadOnlyCollection<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        if (errors.Count == 0)
            throw new ArgumentException(
                "At least one error is required.",
                nameof(errors));

        return new(false, default, errors);
    }
}