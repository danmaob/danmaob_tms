using Microsoft.AspNetCore.Authorization;

namespace DanmaobTms.Api.Platform;

public sealed class PlatformPermissionRequirement : IAuthorizationRequirement
{
    public PlatformPermissionRequirement(string permission)
    {
        Permission = permission;
    }

    public string Permission { get; }
}
