using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace DanmaobTms.Api.Platform;

public sealed class RequirePlatformPermissionAttribute : AuthorizeAttribute, IAuthorizationRequirementData
{
    public RequirePlatformPermissionAttribute(string permission)
    {
        Permission = permission;
        AuthenticationSchemes = PlatformAuthentication.SchemeName;
    }

    public string Permission { get; }

    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        return [new PlatformPermissionRequirement(Permission)];
    }
}
