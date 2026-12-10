using System;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Common;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class RolePermissionTests
{
    private static readonly Guid TenantA = Guid.Parse("9e0f1a2b-3c4d-4e5f-8a6b-7c8d9e0f1a2b");

    [Fact]
    public void Constructor_CatalogPermission_KeepsTheRoleAndThePermission()
    {
        Role role = new Role(TenantA, "Trafico", false);
        RolePermission rolePermission = new RolePermission(role, Permissions.TripsDispatch);
        Assert.Equal(TenantA, rolePermission.TenantId);
        Assert.Equal(role.Id, rolePermission.RoleId);
        Assert.Equal("Trips.Dispatch", rolePermission.Permission);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Trips.Fly")]
    [InlineData("trips.dispatch")]
    public void Constructor_PermissionOutsideTheCatalog_ThrowsArgumentException(string permission)
    {
        Role role = new Role(TenantA, "Trafico", false);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RolePermission(role, permission));
        Assert.Equal("permission", exception.ParamName);
        Assert.StartsWith("The permission is not in the catalog.", exception.Message);
    }

    [Fact]
    public void Constructor_SystemRole_ThrowsArgumentException()
    {
        Role role = new Role(TenantA, "Administrador", true);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RolePermission(role, Permissions.TripsDispatch));
        Assert.Equal("role", exception.ParamName);
        Assert.StartsWith("The system role already has every permission.", exception.Message);
    }

    [Fact]
    public void RolePermission_IsAudited()
    {
        Assert.True(typeof(IAudited).IsAssignableFrom(typeof(RolePermission)));
    }
}
