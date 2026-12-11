using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Roles;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Roles;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Roles;

public sealed class RoleManagementQueryTests
{
    private static readonly Guid TenantA = Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d");
    private static readonly Guid TenantB = Guid.Parse("2b3c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e");

    [Fact]
    public async Task List_SystemRoleFirst_WithEveryPermission()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RoleDatabase.SeedRoleAsync(options, TenantA, "Trafico", false, [Permissions.TripsView]);
        await RoleDatabase.SeedRoleAsync(options, TenantA, "Administrador", true, []);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        IReadOnlyList<RoleSummary> roles = await roleManagement.ListAsync(CancellationToken.None);
        Assert.Equal(2, roles.Count);
        Assert.Equal("Administrador", roles[0].Name);
        Assert.True(roles[0].IsSystem);
        Assert.Equal(Permissions.All.Count, roles[0].Permissions.Count);
        Assert.Equal("Trafico", roles[1].Name);
        string permission = Assert.Single(roles[1].Permissions);
        Assert.Equal("Trips.View", permission);
    }

    [Fact]
    public async Task List_RolesOfAnotherCompany_AreNotListed()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RoleDatabase.SeedRoleAsync(options, TenantB, "Trafico", false, [Permissions.TripsView]);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        IReadOnlyList<RoleSummary> roles = await roleManagement.ListAsync(CancellationToken.None);
        Assert.Empty(roles);
    }

    [Fact]
    public async Task Create_ValidRole_SavesTheTrimmedNameAndEachPermissionOnce()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.CreateAsync("  Patio  ", [Permissions.VehiclesView, Permissions.VehiclesView, Permissions.DriversView], CancellationToken.None);
        RoleSummary? role = result.Role;
        Assert.Equal(RoleCommandStatus.Succeeded, result.Status);
        Assert.NotNull(role);
        Assert.Equal("Patio", role.Name);
        Assert.False(role.IsSystem);
        Assert.Equal(2, role.Permissions.Count);
        Assert.Equal("Drivers.View", role.Permissions[0]);
        Assert.Equal("Vehicles.View", role.Permissions[1]);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int storedPermissions = await readContext.Set<RolePermission>().CountAsync();
        Assert.Equal(2, storedPermissions);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_BlankName_ReturnsInvalidName(string name)
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.CreateAsync(name, [Permissions.VehiclesView], CancellationToken.None);
        Assert.Equal(RoleCommandStatus.InvalidName, result.Status);
        Assert.Null(result.Role);
    }

    [Fact]
    public async Task Create_NameLongerThanTheMaximum_ReturnsInvalidName()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.CreateAsync(new string('R', RoleRules.NameMaxLength + 1), [Permissions.VehiclesView], CancellationToken.None);
        Assert.Equal(RoleCommandStatus.InvalidName, result.Status);
    }

    [Fact]
    public async Task Create_UnknownPermission_ReturnsUnknownPermissionAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.CreateAsync("Patio", [Permissions.VehiclesView, "Trips.Fly"], CancellationToken.None);
        Assert.Equal(RoleCommandStatus.UnknownPermission, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int storedRoles = await readContext.Set<Role>().CountAsync();
        Assert.Equal(0, storedRoles);
    }

    [Fact]
    public async Task Create_NameOfAnotherRole_ReturnsNameTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RoleDatabase.SeedRoleAsync(options, TenantA, "Patio", false, [Permissions.VehiclesView]);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.CreateAsync("Patio", [Permissions.DriversView], CancellationToken.None);
        Assert.Equal(RoleCommandStatus.NameTaken, result.Status);
    }
}
