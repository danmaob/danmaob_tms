using System;
using System.Collections.Generic;
using DanmaobTms.Application.Roles;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Roles;
using Xunit;

namespace DanmaobTms.Tests.Roles;

public sealed class RoleRulesTests
{
    private static readonly Guid TenantA = Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d");

    [Fact]
    public void ToSummary_SystemRole_HasEveryPermission()
    {
        Role role = new Role(TenantA, "Administrador", true);
        RoleSummary summary = RoleRules.ToSummary(role, []);
        Assert.True(summary.IsSystem);
        Assert.Equal(Permissions.All.Count, summary.Permissions.Count);
    }

    [Fact]
    public void ToSummary_EditableRole_HasOnlyItsCodesInOrder()
    {
        Role yard = new Role(TenantA, "Patio", false);
        Role traffic = new Role(TenantA, "Trafico", false);
        List<RolePermission> rolePermissions = new List<RolePermission> { new RolePermission(yard, Permissions.VehiclesView), new RolePermission(traffic, Permissions.TripsView), new RolePermission(yard, Permissions.DriversView) };
        RoleSummary summary = RoleRules.ToSummary(yard, rolePermissions);
        Assert.Equal("Patio", summary.Name);
        Assert.False(summary.IsSystem);
        Assert.Equal(2, summary.Permissions.Count);
        Assert.Equal("Drivers.View", summary.Permissions[0]);
        Assert.Equal("Vehicles.View", summary.Permissions[1]);
    }

    [Fact]
    public void IsValidName_NamesUpToTheMaximum_ReturnTrue()
    {
        Assert.True(RoleRules.IsValidName("R"));
        Assert.True(RoleRules.IsValidName(new string('R', RoleRules.NameMaxLength)));
    }

    [Fact]
    public void IsValidName_EmptyOrLongerThanTheMaximum_ReturnsFalse()
    {
        Assert.False(RoleRules.IsValidName(""));
        Assert.False(RoleRules.IsValidName(new string('R', RoleRules.NameMaxLength + 1)));
    }

    [Fact]
    public void AreCatalogCodes_CatalogCodesOrNone_ReturnsTrue()
    {
        Assert.True(RoleRules.AreCatalogCodes([Permissions.TripsView, Permissions.InvoicesStamp]));
        Assert.True(RoleRules.AreCatalogCodes([]));
    }

    [Fact]
    public void AreCatalogCodes_UnknownCode_ReturnsFalse()
    {
        Assert.False(RoleRules.AreCatalogCodes([Permissions.TripsView, "Trips.Fly"]));
    }
}
