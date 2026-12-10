using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace DanmaobTms.Api.Authorization;

public sealed class RequirePermissionAttribute : AuthorizeAttribute, IAuthorizationRequirementData
{
    public RequirePermissionAttribute(string permission)
    {
        Permission = permission;
    }

    public string Permission { get; }

    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        return [new PermissionRequirement(Permission)];
    }
}
