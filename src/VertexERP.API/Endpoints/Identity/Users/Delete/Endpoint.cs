using Microsoft.AspNetCore.Builder;
using VertexERP.API.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexERP.Application.Modules.Identity.Users.Delete;
using VertexERP.Application.Common.Extensions;
using VertexERP.Application.Common.Security;
using VertexERP.Application.Shared.Constant;
using VertexERP.Application.Common.Results;

namespace VertexERP.API.Endpoints.Identity.Users.Delete;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("users/{id:guid}", HandleAsync)
            .HasPermission(SecurityPerms.Identity.Manage)
            .MapToApiVersion(1, 0)
            .WithTags(Tags.Identity)
            .Produces<Result<Response>>(StatusCodes.Status200OK);
    }

    private static async Task<IResult> HandleAsync(Guid id,Handler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id,cancellationToken);

        return result.ToHttpResult();
    }
}