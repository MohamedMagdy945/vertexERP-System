using VertexERP.API.Extensions;
using VertexERP.Application.Shared.Pagination;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexERP.Application.Modules.Identity.Roles.Get;
using VertexERP.Application.Common.Extensions;
using VertexERP.Application.Common.Security;
using VertexERP.Application.Shared.Constant;
using VertexERP.Application.Common.Results;

namespace VertexERP.API.Endpoints.Identity.Roles.Get;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("roles", HandleAsync)
            .HasPermission(SecurityPerms.Identity.View)
            .MapToApiVersion(1, 0)
            .WithTags(Tags.Identity)
            .Produces<Result<Page<Response>>>(StatusCodes.Status200OK);
    }

    private static async Task<IResult> HandleAsync([AsParameters] Request request, Handler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.ToHttpResult();
    }
}