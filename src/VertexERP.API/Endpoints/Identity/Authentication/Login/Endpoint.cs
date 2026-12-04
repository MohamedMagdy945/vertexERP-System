using Microsoft.AspNetCore.Builder;
using VertexERP.API.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexERP.Application.Modules.Identity.Authentication.Login;
using VertexERP.Application.Common.Extensions;
using VertexERP.Application.Shared.Constant;
using VertexERP.Application.Common.Results;

namespace VertexERP.API.Endpoints.Identity.Authentication.Login;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/authentication/login", HandleAsync)
            .AddValidation<Request>()
            .MapToApiVersion(1, 0)
            .WithTags(Tags.Authentication)
            .Produces<Result<Response>>(StatusCodes.Status200OK);
    }

    private static async Task<IResult> HandleAsync(Request request,Handler handler, HttpContext httpContext,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        if (!result.IsSuccess || result.Value is null)
            return result.ToHttpResult();

        httpContext.Response.SetRefreshTokenCookie(result.Value.RefreshToken, httpContext.Request.IsHttps);

        var response = new Response
        {
            User = result.Value.User,
            AccessToken = result.Value.AccessToken
        };

        return Result<Response>.Success(response).ToHttpResult();
    }
}