using VertexERP.Domain.Modules.Identity.Entities;

namespace VertexERP.Application.Modules.Identity.Users.Get;

public static class Projection
{
    public static IQueryable<Response> ToResponse(this IQueryable<User> query)
    {
        return query.Select(u => new Response
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            IsActive = u.IsActive,
            PortalType = u.PortalType.ToString(),
            CreatedAt = u.CreatedAt,
            Roles = u.UserRoles.Select(r => r.Role.Name).ToList()
        });
    }
};