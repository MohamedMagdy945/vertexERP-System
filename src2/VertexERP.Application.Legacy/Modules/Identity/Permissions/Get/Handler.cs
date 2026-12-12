using VertexERP.Application.Common.Abstractions.Endpoint;
using VertexERP.Application.Common.Results;
using VertexERP.Application.Common.Security;

namespace VertexERP.Application.Modules.Identity.Permissions.Get;

public sealed class Handler() : IHandler
{
    public async Task<Result<Response>> HandleAsync(CancellationToken ct)
    {
        var allPermissions = SecurityPerms.All;

        return Result<Response>.Success(new Response
        {
            Permissions = allPermissions
        });
    }
}