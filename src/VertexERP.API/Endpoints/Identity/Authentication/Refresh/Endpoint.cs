using Microsoft.AspNetCore.Builder;
using VertexERP.API.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexERP.Application.Modules.Identity.Authentication.Refresh;
using VertexERP.Application.Common.Extensions;
using VertexERP.Application.Shared.Constant;
using VertexERP.Application.Common.Results;

namespace VertexERP.API.Endpoints.Identity.Authentication.Refresh;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/authentication/refresh", HandleAsync)
            .MapToApiVersion(1, 0)
            .WithTags(Tags.Authentication)
            .Produces<Result<Response>>(StatusCodes.Status200OK);
    }

    private static async Task<IResult> HandleAsync(
        Handler handler,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var refreshToken = httpContext.Request.GetRefreshToken();

        if (refreshToken is null)
            return Result<Response>.Unauthorized().ToHttpResult();

        var result = await handler.HandleAsync(new Request(refreshToken), cancellationToken);

        if (!result.IsSuccess || result.Value is null)
            return result.ToHttpResult();

        httpContext.Response.SetRefreshTokenCookie(result.Value.RefreshToken, httpContext.Request.IsHttps);

        var response = new Response
        {
            User = result.Value.User,
            AccessToken = result.Value.AccessToken,
        };

        return Result<Response>.Success(response).ToHttpResult();
    }
}