using System;
using System.Linq;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class RolePermission : TenantOwnedEntity, IAudited
{
    public const int PermissionMaxLength = 100;

    public RolePermission(Role role, string permission) : base(role.TenantId)
    {
        if (role.IsSystem)
        {
            throw new ArgumentException("The system role already has every permission.", nameof(role));
        }

        if (Permissions.All.Contains(permission) == false)
        {
            throw new ArgumentException("The permission is not in the catalog.", nameof(permission));
        }

        RoleId = role.Id;
        Permission = permission;
    }

    protected RolePermission()
    {
        Permission = string.Empty;
    }

    public Guid RoleId { get; private set; }
    public string Permission { get; private set; }
}
