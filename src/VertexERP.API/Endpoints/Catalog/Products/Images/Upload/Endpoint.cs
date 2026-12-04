using Microsoft.AspNetCore.Builder;
using VertexERP.API.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using VertexERP.Application.Modules.Catalog.Products.Images.Upload;
using VertexERP.Application.Common.Extensions;
using VertexERP.Application.Common.Security;
using VertexERP.Application.Shared.Constant;
using VertexERP.Application.Common.Results;

namespace VertexERP.API.Endpoints.Catalog.Products.Images.Upload;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("products/{productId:guid}/images", HandleAsync)
            .HasPermission(SecurityPerms.Catalog.Manage)
            .MapToApiVersion(1, 0)
            .WithTags(Tags.Catalog)
            .DisableAntiforgery()
            .Produces<Result<Response>>(StatusCodes.Status200OK);
    }
    private static async Task<IResult> HandleAsync(Guid productId, [FromForm] Request request, Handler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(productId, request, ct);

        return result.ToHttpResult();
    }
}