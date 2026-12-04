using Microsoft.AspNetCore.Builder;
using VertexERP.API.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexERP.Application.Modules.Inventory.Stocks.GetByProduct;
using VertexERP.Application.Common.Extensions;
using VertexERP.Application.Common.Security;
using VertexERP.Application.Shared.Constant;
using VertexERP.Application.Common.Results;

namespace VertexERP.API.Endpoints.Inventory.Stocks.GetByProduct;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("stocks/products/{productId:guid}", HandleAsync)
            .HasPermission(SecurityPerms.Inventory.View)
            .MapToApiVersion(1, 0)
            .WithTags(Tags.Catalog)
            .Produces<Result<Response>>(StatusCodes.Status200OK);
    }

    private static async Task<IResult> HandleAsync(Guid productId, Handler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(new Request(productId), ct);

        return result.ToHttpResult();
    }

}