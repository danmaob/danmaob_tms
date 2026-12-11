using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Application.Roles;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;

namespace DanmaobTms.Infrastructure.Roles;

public static class RoleRules
{
    public const int NameMaxLength = 100;
    public static RoleSummary ToSummary(Role role, IReadOnlyList<RolePermission> rolePermissions)
    {
        if (role.IsSystem)
        {
            return new RoleSummary(role.Id, role.Name, true, Permissions.All);
        }

        List<string> codes = rolePermissions.Where(rolePermission => rolePermission.RoleId == role.Id).Select(rolePermission => rolePermission.Permission).Order().ToList();
        return new RoleSummary(role.Id, role.Name, false, codes);
    }

    public static bool IsValidName(string name)
    {
        return name.Length > 0 && name.Length <= NameMaxLength;
    }

    public static bool AreCatalogCodes(IReadOnlyList<string> permissions)
    {
        return permissions.All(code => Permissions.All.Contains(code));
    }
}
