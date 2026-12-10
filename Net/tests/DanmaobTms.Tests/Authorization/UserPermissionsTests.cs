using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Authorization;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Authorization;

public sealed class UserPermissionsTests
{
    private static readonly Guid OtherTenantId = Guid.Parse("6f7a8b9c-0d1e-4f2a-8b3c-4d5e6f7a8b9c");
    private static async Task AssignSystemRoleAsync(DbContextOptions<TmsDbContext> options, TenantMembership membership)
    {
        using TmsDbContext context = new TmsDbContext(options, new FixedCurrentTenant(membership.TenantId), new SystemCurrentUser(), TimeProvider.System);
        Role role = new Role(membership.TenantId, RoleTemplates.AdministratorName, true);
        context.Set<Role>().Add(role);
        context.Set<MembershipRole>().Add(new MembershipRole(membership, role));
        await context.SaveChangesAsync();
    }
    private static async Task AssignRoleAsync(DbContextOptions<TmsDbContext> options, TenantMembership membership, string roleName, string permission)
    {
        using TmsDbContext context = new TmsDbContext(options, new FixedCurrentTenant(membership.TenantId), new SystemCurrentUser(), TimeProvider.System);
        Role role = new Role(membership.TenantId, roleName, false);
        context.Set<Role>().Add(role);
        context.Set<MembershipRole>().Add(new MembershipRole(membership, role));
        context.Set<RolePermission>().Add(new RolePermission(role, permission));
        await context.SaveChangesAsync();
    }
    private static async Task<bool> HasPermissionAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, Guid userId, string permission)
    {
        using TmsDbContext context = new TmsDbContext(options, new FixedCurrentTenant(tenantId), new SystemCurrentUser(), TimeProvider.System);
        UserPermissions userPermissions = new UserPermissions(context);
        return await userPermissions.HasPermissionAsync(userId, permission, CancellationToken.None);
    }

    [Fact]
    public async Task HasPermission_SystemRole_AllowsAPermissionOfNoTemplate()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AssignSystemRoleAsync(options, membership);
        bool allowed = await HasPermissionAsync(options, membership.TenantId, membership.UserId, Permissions.SettlementsApprove);
        Assert.True(allowed);
    }

    [Fact]
    public async Task HasPermission_RoleWithThePermission_Allows()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AssignRoleAsync(options, membership, "Trafico", Permissions.TripsDispatch);
        bool allowed = await HasPermissionAsync(options, membership.TenantId, membership.UserId, Permissions.TripsDispatch);
        Assert.True(allowed);
    }

    [Fact]
    public async Task HasPermission_RoleWithoutThePermission_DoesNotAllow()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AssignRoleAsync(options, membership, "Trafico", Permissions.TripsDispatch);
        bool allowed = await HasPermissionAsync(options, membership.TenantId, membership.UserId, Permissions.InvoicesCancel);
        Assert.False(allowed);
    }

    [Fact]
    public async Task HasPermission_TwoRoles_UsesTheUnionOfTheirPermissions()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AssignRoleAsync(options, membership, "Trafico", Permissions.TripsDispatch);
        await AssignRoleAsync(options, membership, "Facturacion", Permissions.InvoicesStamp);
        bool canDispatch = await HasPermissionAsync(options, membership.TenantId, membership.UserId, Permissions.TripsDispatch);
        bool canStamp = await HasPermissionAsync(options, membership.TenantId, membership.UserId, Permissions.InvoicesStamp);
        Assert.True(canDispatch);
        Assert.True(canStamp);
    }

    [Fact]
    public async Task HasPermission_NoRole_DoesNotAllow()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        bool allowed = await HasPermissionAsync(options, membership.TenantId, membership.UserId, Permissions.TripsView);
        Assert.False(allowed);
    }

    [Fact]
    public async Task HasPermission_InactiveAccess_DoesNotAllow()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AssignSystemRoleAsync(options, membership);
        await SessionDatabase.DeactivateMembershipAsync(options, membership);
        bool allowed = await HasPermissionAsync(options, membership.TenantId, membership.UserId, Permissions.TripsView);
        Assert.False(allowed);
    }

    [Fact]
    public async Task HasPermission_AnotherCompany_DoesNotAllow()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AssignSystemRoleAsync(options, membership);
        bool allowed = await HasPermissionAsync(options, OtherTenantId, membership.UserId, Permissions.TripsView);
        Assert.False(allowed);
    }
}
