namespace VertexERP.API.Infrastructure.Filters;

using FluentValidation;
using Microsoft.AspNetCore.Http;
using VertexERP.API.Extensions;
using VertexERP.Application.Common.Results;

public sealed class ValidationFilter<TRequest>(IValidator<TRequest>? validator = null)
    : IEndpointFilter where TRequest : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        if (validator is null)
            return await next(context);

        var request = context.Arguments.OfType<TRequest>().FirstOrDefault();

        if (request is null)
            return await next(context);

        var validationResult = await validator.ValidateAsync(request, context.HttpContext.RequestAborted);

        if (!validationResult.IsValid)
        {
            IReadOnlyList<string> errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();

            var result = Result<object>.ValidationFailed(errors);

            return result.ToHttpResult();
        }

        return await next(context);
    }
}