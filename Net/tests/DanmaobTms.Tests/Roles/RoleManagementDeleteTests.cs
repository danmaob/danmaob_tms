using System;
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

public sealed class RoleManagementDeleteTests
{
    private static readonly Guid TenantA = Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d");
    private static readonly Guid TenantB = Guid.Parse("2b3c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e");
    private static readonly Guid MissingRoleId = Guid.Parse("3c4d5e6f-7a8b-4c9d-8e1f-2a3b4c5d6e7f");

    [Fact]
    public async Task Delete_UnassignedRole_RemovesItAndItsPermissions()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Role yard = await RoleDatabase.SeedRoleAsync(options, TenantA, "Patio", false, [Permissions.VehiclesView, Permissions.DriversView]);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandStatus status = await roleManagement.DeleteAsync(yard.Id, CancellationToken.None);
        Assert.Equal(RoleCommandStatus.Succeeded, status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int storedRoles = await readContext.Set<Role>().CountAsync();
        int storedPermissions = await readContext.Set<RolePermission>().CountAsync();
        Assert.Equal(0, storedRoles);
        Assert.Equal(0, storedPermissions);
    }

    [Fact]
    public async Task Delete_AssignedRole_ReturnsInUseAndKeepsIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        Role yard = await RoleDatabase.SeedRoleAsync(options, membership.TenantId, "Patio", false, [Permissions.VehiclesView]);
        await RoleDatabase.AssignAsync(options, membership, yard);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(membership.TenantId));
        RoleCommandStatus status = await roleManagement.DeleteAsync(yard.Id, CancellationToken.None);
        Assert.Equal(RoleCommandStatus.InUse, status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        int storedRoles = await readContext.Set<Role>().CountAsync();
        Assert.Equal(1, storedRoles);
    }

    [Fact]
    public async Task Delete_SystemRole_ReturnsSystemRole()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Role administrator = await RoleDatabase.SeedRoleAsync(options, TenantA, "Administrador", true, []);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandStatus status = await roleManagement.DeleteAsync(administrator.Id, CancellationToken.None);
        Assert.Equal(RoleCommandStatus.SystemRole, status);
    }

    [Fact]
    public async Task Delete_MissingRole_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandStatus status = await roleManagement.DeleteAsync(MissingRoleId, CancellationToken.None);
        Assert.Equal(RoleCommandStatus.NotFound, status);
    }

    [Fact]
    public async Task Delete_RoleOfAnotherCompany_ReturnsNotFoundAndKeepsIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Role yard = await RoleDatabase.SeedRoleAsync(options, TenantB, "Patio", false, [Permissions.VehiclesView]);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoleManagement roleManagement = new RoleManagement(context, new FixedCurrentTenant(TenantA));
        RoleCommandStatus status = await roleManagement.DeleteAsync(yard.Id, CancellationToken.None);
        Assert.Equal(RoleCommandStatus.NotFound, status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantB);
        int storedRoles = await readContext.Set<Role>().CountAsync();
        Assert.Equal(1, storedRoles);
    }
}
