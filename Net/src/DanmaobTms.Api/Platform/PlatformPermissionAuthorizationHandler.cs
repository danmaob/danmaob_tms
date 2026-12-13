using System.Linq;
using System.Threading.Tasks;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace DanmaobTms.Api.Platform;

public sealed class PlatformPermissionAuthorizationHandler : AuthorizationHandler<PlatformPermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PlatformPermissionRequirement requirement)
    {
        bool authenticated = context.User.Identity?.IsAuthenticated ?? false;

        if (authenticated == false)
        {
            return Task.CompletedTask;
        }

        if (PlatformPermissions.All.Contains(requirement.Permission))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
