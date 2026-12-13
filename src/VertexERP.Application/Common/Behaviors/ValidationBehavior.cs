using FluentValidation;
using Mediator;
using VertexERP.Application.Common.Results;

namespace VertexERP.Application.Common.Behaviors;

/// <summary>Runs every FluentValidation validator for a message and throws a ValidationException on failure.</summary>
public sealed class ValidationBehavior<TMessage, TResponse>(
    IEnumerable<IValidator<TMessage>> validators)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
    where TResponse : IResult<TResponse>
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        var errors = new List<Error>();

        foreach (var validator in validators)
        {
            var validationResult = await validator.ValidateAsync(
                new ValidationContext<TMessage>(message),
                cancellationToken);

            errors.AddRange(
                validationResult.Errors.Select(error =>
                    new Error(
                        error.ErrorCode,
                        error.ErrorMessage,
                        error.PropertyName)));
        }

        if (errors.Count > 0)
            return TResponse.Failure(errors);

        return await next(message, cancellationToken);
    }
}