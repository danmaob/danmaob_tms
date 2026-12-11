using System;
using System.Collections.Generic;
using System.Linq;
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

public sealed class RoleManagementUpdateTests
{
    private static readonly Guid TenantA = Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d");
    private static readonly Guid TenantB = Guid.Parse("2b3c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e");
    private static readonly Guid MissingRoleId = Guid.Parse("3c4d5e6f-7a8b-4c9d-8e1f-2a3b4c5d6e7f");

    [Fact]
    public async Task Update_EditableRole_RenamesItAndReplacesItsPermissions()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Role yard = await RoleDatabase.SeedRoleAsync(options, TenantA, "Patio", false, [Permissions.VehiclesView, Permissions.DriversView]);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.UpdateAsync(yard.Id, "Taller", [Permissions.VehiclesView, Permissions.VehiclesManage], CancellationToken.None);
        RoleSummary? role = result.Role;
        Assert.Equal(RoleCommandStatus.Succeeded, result.Status);
        Assert.NotNull(role);
        Assert.Equal("Taller", role.Name);
        Assert.Equal(2, role.Permissions.Count);
        Assert.Equal("Vehicles.Manage", role.Permissions[0]);
        Assert.Equal("Vehicles.View", role.Permissions[1]);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        List<string> stored = await readContext.Set<RolePermission>().Select(rolePermission => rolePermission.Permission).OrderBy(code => code).ToListAsync();
        Assert.Equal(new List<string> { "Vehicles.Manage", "Vehicles.View" }, stored);
    }

    [Fact]
    public async Task Update_SameName_KeepsTheNameAndChangesThePermissions()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Role yard = await RoleDatabase.SeedRoleAsync(options, TenantA, "Patio", false, [Permissions.VehiclesView]);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.UpdateAsync(yard.Id, "Patio", [Permissions.DriversView], CancellationToken.None);
        RoleSummary? role = result.Role;
        Assert.Equal(RoleCommandStatus.Succeeded, result.Status);
        Assert.NotNull(role);
        Assert.Equal("Patio", role.Name);
        string permission = Assert.Single(role.Permissions);
        Assert.Equal("Drivers.View", permission);
    }

    [Fact]
    public async Task Update_SystemRole_ReturnsSystemRoleAndKeepsIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Role administrator = await RoleDatabase.SeedRoleAsync(options, TenantA, "Administrador", true, []);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.UpdateAsync(administrator.Id, "Jefe", [Permissions.TripsView], CancellationToken.None);
        Assert.Equal(RoleCommandStatus.SystemRole, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Role stored = await readContext.Set<Role>().SingleAsync();
        Assert.Equal("Administrador", stored.Name);
    }

    [Fact]
    public async Task Update_MissingRole_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.UpdateAsync(MissingRoleId, "Patio", [Permissions.VehiclesView], CancellationToken.None);
        Assert.Equal(RoleCommandStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task Update_NameOfAnotherRole_ReturnsNameTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Role yard = await RoleDatabase.SeedRoleAsync(options, TenantA, "Patio", false, [Permissions.VehiclesView]);
        await RoleDatabase.SeedRoleAsync(options, TenantA, "Taller", false, [Permissions.VehiclesManage]);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.UpdateAsync(yard.Id, "Taller", [Permissions.VehiclesView], CancellationToken.None);
        Assert.Equal(RoleCommandStatus.NameTaken, result.Status);
    }

    [Fact]
    public async Task Update_RoleOfAnotherCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Role yard = await RoleDatabase.SeedRoleAsync(options, TenantB, "Patio", false, [Permissions.VehiclesView]);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandResult result = await roleManagement.UpdateAsync(yard.Id, "Taller", [Permissions.VehiclesView], CancellationToken.None);
        Assert.Equal(RoleCommandStatus.NotFound, result.Status);
    }
}
