using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Roles;

public static class RoleDatabase
{
    public static TmsDbContext CreateContext(DbContextOptions<TmsDbContext> options, Guid tenantId)
    {
        return new TmsDbContext(options, new FixedCurrentTenant(tenantId), new SystemCurrentUser(), TimeProvider.System);
    }

    public static async Task<Role> SeedRoleAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, string name, bool isSystem, IReadOnlyList<string> permissions)
    {
        using TmsDbContext context = CreateContext(options, tenantId);
        Role role = new Role(tenantId, name, isSystem);
        context.Set<Role>().Add(role);
        context.Set<RolePermission>().AddRange(permissions.Select(code => new RolePermission(role, code)));
        await context.SaveChangesAsync();
        return role;
    }

    public static async Task AssignAsync(DbContextOptions<TmsDbContext> options, TenantMembership membership, Role role)
    {
        using TmsDbContext context = CreateContext(options, membership.TenantId);
        context.Set<MembershipRole>().Add(new MembershipRole(membership, role));
        await context.SaveChangesAsync();
    }
}
