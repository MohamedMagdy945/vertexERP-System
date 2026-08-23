using VertexERP.Domain.Modules.Identity.Enum;

namespace VertexERP.Application.Modules.Identity.Users.Create;

public sealed record Request(
    string Name,
    string Email, 
    PortalType PortalType,
    IReadOnlyCollection<Guid> RoleIds);