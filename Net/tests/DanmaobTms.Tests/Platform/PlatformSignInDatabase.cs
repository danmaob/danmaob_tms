using System;
using System.Threading.Tasks;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Platform;

public static class PlatformSignInDatabase
{
    public const string Email = "root@example.com";

    public const string Password = "correct horse battery staple";

    public const string IpAddress = "203.0.113.9";

    public static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

    public static readonly PlatformSignInPolicy Policy = new PlatformSignInPolicy(3, TimeSpan.FromMinutes(15));

    public static DbContextOptions<TmsDbContext> CreateOptions()
    {
        return new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
    }

    public static TmsDbContext CreateContext(DbContextOptions<TmsDbContext> options)
    {
        return new TmsDbContext(options, new UnresolvedCurrentTenant(), new SystemCurrentUser(), TimeProvider.System);
    }

    public static PlatformSignIn CreateSignIn(TmsDbContext context, FakePlatformAccessTokenIssuer issuer, TimeProvider clock)
    {
        return new PlatformSignIn(context, new PlatformAdminPasswordHasher(), issuer, Policy, clock);
    }

    public static async Task<PlatformAdmin> SeedAdminAsync(DbContextOptions<TmsDbContext> options)
    {
        PlatformAdmin admin = new PlatformAdmin(Email);
        admin.SetPasswordHash(new PlatformAdminPasswordHasher().HashPassword(admin, Password));
        using TmsDbContext context = CreateContext(options);
        context.Set<PlatformAdmin>().Add(admin);
        await context.SaveChangesAsync();
        return admin;
    }

    public static async Task<PlatformAdmin> SeedAdminWithoutPasswordAsync(DbContextOptions<TmsDbContext> options)
    {
        PlatformAdmin admin = new PlatformAdmin(Email);
        using TmsDbContext context = CreateContext(options);
        context.Set<PlatformAdmin>().Add(admin);
        await context.SaveChangesAsync();
        return admin;
    }

    public static async Task DeactivateAdminAsync(DbContextOptions<TmsDbContext> options, Guid platformAdminId)
    {
        using TmsDbContext context = CreateContext(options);
        PlatformAdmin admin = await context.Set<PlatformAdmin>().SingleAsync(candidate => candidate.Id == platformAdminId);
        admin.Deactivate();
        await context.SaveChangesAsync();
    }
}
