using Microsoft.AspNetCore.Builder;
using VertexERP.API.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexERP.Application.Modules.HR.Employees;
using VertexERP.Application.Common.Extensions;
using VertexERP.Application.Shared.Constant;
using VertexERP.Application.Common.Results;

namespace VertexERP.API.Endpoints.HR.Employees;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("employees", HandleAsync)
            .RequireAuthorization()
            .MapToApiVersion(1, 0)
            .WithTags(Tags.Notifications)
            .Produces<Result<Response>>(StatusCodes.Status200OK);
    }
    private static async Task<IResult> HandleAsync(Request request, Handler handler,
       CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.ToHttpResult();
    }
}