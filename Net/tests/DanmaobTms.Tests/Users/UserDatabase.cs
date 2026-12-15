using System;
using System.Threading.Tasks;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Users;
using DanmaobTms.Tests.Api;
using DanmaobTms.Tests.Authorization;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Users;

public static class UserDatabase
{
    public static async Task<TenantMembership> SeedMemberAsync(DbContextOptions<TmsDbContext> options, TenantMembership existing, string email, string displayName)
    {
        using TmsDbContext context = new TmsDbContext(options, new FixedCurrentTenant(existing.TenantId), new SystemCurrentUser(), TimeProvider.System);
        Tenant tenant = await context.Set<Tenant>().SingleAsync(candidate => candidate.Id == existing.TenantId);
        User user = new User(existing.CustomerAccountId, email, displayName);
        TenantMembership membership = new TenantMembership(tenant, user);
        context.Set<User>().Add(user);
        context.Set<TenantMembership>().Add(membership);
        await context.SaveChangesAsync();
        return membership;
    }

    public static UserManagement CreateManagement(TmsDbContext context, Guid tenantId, Guid? currentUserId, FakePasswordReset passwordReset, RecordingSessionRenewal sessionRenewal)
    {
        return new UserManagement(context, new FixedCurrentTenant(tenantId), new StubCurrentUser(currentUserId), passwordReset, sessionRenewal);
    }
}
