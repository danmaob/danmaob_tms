using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace DanmaobTms.Tests.Authorization;

public sealed class PermissionAuthorizationHandlerTests
{
    private static readonly Guid UserId = Guid.Parse("4d5e6f7a-8b9c-4d0e-9f1a-2b3c4d5e6f7a");

    [Fact]
    public async Task Handle_UserWithThePermission_Succeeds()
    {
        FakeUserPermissions userPermissions = new FakeUserPermissions(true);
        PermissionAuthorizationHandler handler = new PermissionAuthorizationHandler(new StubCurrentUser(UserId), userPermissions);
        PermissionRequirement requirement = new PermissionRequirement(Permissions.RolesView);
        AuthorizationHandlerContext context = new AuthorizationHandlerContext(new List<IAuthorizationRequirement> { requirement }, new ClaimsPrincipal(), null);
        await handler.HandleAsync(context);
        Assert.True(context.HasSucceeded);
    }

    [Fact]
    public async Task Handle_UserWithoutThePermission_DoesNotSucceed()
    {
        FakeUserPermissions userPermissions = new FakeUserPermissions(false);
        PermissionAuthorizationHandler handler = new PermissionAuthorizationHandler(new StubCurrentUser(UserId), userPermissions);
        PermissionRequirement requirement = new PermissionRequirement(Permissions.RolesView);
        AuthorizationHandlerContext context = new AuthorizationHandlerContext(new List<IAuthorizationRequirement> { requirement }, new ClaimsPrincipal(), null);
        await handler.HandleAsync(context);
        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task Handle_NoUser_DoesNotAskAndDoesNotSucceed()
    {
        FakeUserPermissions userPermissions = new FakeUserPermissions(true);
        PermissionAuthorizationHandler handler = new PermissionAuthorizationHandler(new StubCurrentUser(null), userPermissions);
        PermissionRequirement requirement = new PermissionRequirement(Permissions.RolesView);
        AuthorizationHandlerContext context = new AuthorizationHandlerContext(new List<IAuthorizationRequirement> { requirement }, new ClaimsPrincipal(), null);
        await handler.HandleAsync(context);
        Assert.False(context.HasSucceeded);
        Assert.Equal(0, userPermissions.Calls);
    }

    [Fact]
    public async Task Handle_AsksOnceForTheUserAndTheRequiredPermission()
    {
        FakeUserPermissions userPermissions = new FakeUserPermissions(true);
        PermissionAuthorizationHandler handler = new PermissionAuthorizationHandler(new StubCurrentUser(UserId), userPermissions);
        PermissionRequirement requirement = new PermissionRequirement(Permissions.RolesManage);
        AuthorizationHandlerContext context = new AuthorizationHandlerContext(new List<IAuthorizationRequirement> { requirement }, new ClaimsPrincipal(), null);
        await handler.HandleAsync(context);
        Assert.Equal(1, userPermissions.Calls);
        Assert.Equal(UserId, userPermissions.LastUserId);
        Assert.Equal("Roles.Manage", userPermissions.LastPermission);
    }
}
