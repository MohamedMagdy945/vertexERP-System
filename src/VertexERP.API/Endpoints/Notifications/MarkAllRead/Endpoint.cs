using Microsoft.AspNetCore.Builder;
using VertexERP.API.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexERP.Application.Modules.Notifications.MarkAllRead;
using VertexERP.Application.Common.Extensions;
using VertexERP.Application.Shared.Constant;
using VertexERP.Application.Common.Results;

namespace VertexERP.API.Endpoints.Notifications.MarkAllRead;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("notifications/mark-all-read", HandleAsync)
            .RequireAuthorization()
            .MapToApiVersion(1, 0)
            .WithTags(Tags.Notifications)
            .Produces<Result<Response>>(StatusCodes.Status200OK);
    }

    private static async Task<IResult> HandleAsync(Handler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(ct);

        return result.ToHttpResult();
    }
}