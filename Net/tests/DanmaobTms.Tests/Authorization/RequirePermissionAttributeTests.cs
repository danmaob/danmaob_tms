using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace DanmaobTms.Tests.Authorization;

public sealed class RequirePermissionAttributeTests
{
    [Fact]
    public void GetRequirements_ReturnsOneRequirementWithThePermission()
    {
        RequirePermissionAttribute attribute = new RequirePermissionAttribute(Permissions.RolesManage);
        List<IAuthorizationRequirement> requirements = attribute.GetRequirements().ToList();
        IAuthorizationRequirement requirement = Assert.Single(requirements);
        PermissionRequirement permissionRequirement = Assert.IsType<PermissionRequirement>(requirement);
        Assert.Equal("Roles.Manage", permissionRequirement.Permission);
    }

    [Fact]
    public void Attribute_HasNoPolicyAndNoRoles()
    {
        RequirePermissionAttribute attribute = new RequirePermissionAttribute(Permissions.RolesView);
        Assert.Equal("Roles.View", attribute.Permission);
        Assert.Null(attribute.Policy);
        Assert.Null(attribute.Roles);
    }
}
