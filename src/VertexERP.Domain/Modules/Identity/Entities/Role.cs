using VertexERP.Domain.Common;

namespace VertexERP.Domain.Modules.Identity.Entities;

public class Role : Entity
{
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }

    public ICollection<UserRole> UserRoles { get; } = [];
    public ICollection<RolePermission> RolePermissions { get; } = [];
    private Role() { }

    public Role(string name, string? description = null)
    {
        Name = name;
        Description = description;
    }

    public void Update(string name, string? description = null)
    {
        Name = name;
        Description = description;
    }
    public void AddPermission(string permission)
    {
        if (RolePermissions.Any(x => x.Permission == permission))
            return;

        RolePermissions.Add(new RolePermission(Id, permission));
    }
    public void RemovePermission(RolePermission rolePermission)
    {
        RolePermissions.Remove(rolePermission);
    }
}
