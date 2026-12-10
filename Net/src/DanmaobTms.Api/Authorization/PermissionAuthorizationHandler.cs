using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Authorization;
using DanmaobTms.Application.Identity;
using Microsoft.AspNetCore.Authorization;

namespace DanmaobTms.Api.Authorization;

public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly ICurrentUser _currentUser;

    private readonly IUserPermissions _userPermissions;

    public PermissionAuthorizationHandler(ICurrentUser currentUser, IUserPermissions userPermissions)
    {
        _currentUser = currentUser;
        _userPermissions = userPermissions;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        Guid? userId = _currentUser.UserId;

        if (userId is null)
        {
            return;
        }

        bool allowed = await _userPermissions.HasPermissionAsync(userId.Value, requirement.Permission, CancellationToken.None);

        if (allowed)
        {
            context.Succeed(requirement);
        }
    }
}
