using System;
using System.Threading.Tasks;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Identity;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Tests.Identity;

public static class SessionDatabase
{
    public const string Email = "ana@example.com";

    public const string Password = "correct horse battery staple";

    public static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);

    public static readonly SessionPolicy Policy = new SessionPolicy(TimeSpan.FromDays(7), 3, TimeSpan.FromMinutes(15));

    public static DbContextOptions<TmsDbContext> CreateOptions()
    {
        return new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
    }

    public static TmsDbContext CreateContext(DbContextOptions<TmsDbContext> options)
    {
        return new TmsDbContext(options, new UnresolvedCurrentTenant(), new SystemCurrentUser(), TimeProvider.System);
    }

    public static JwtAccessTokenIssuer CreateAccessTokenIssuer(TimeProvider clock)
    {
        SessionTokenOptions tokenOptions = new SessionTokenOptions();
        tokenOptions.SigningKey = "0123456789abcdef0123456789abcdef";
        tokenOptions.Issuer = "danmaob-tms";
        tokenOptions.Audience = "danmaob-tms-web";
        tokenOptions.AccessTokenMinutes = 15;
        tokenOptions.RefreshTokenDays = 7;
        tokenOptions.MaxFailedLoginAttempts = 3;
        tokenOptions.LockoutMinutes = 15;
        return new JwtAccessTokenIssuer(Options.Create(tokenOptions), clock);
    }

    public static PasswordSignIn CreateSignIn(TmsDbContext context, TimeProvider clock)
    {
        return new PasswordSignIn(context, new UserPasswordHasher(), CreateAccessTokenIssuer(clock), new RandomRefreshTokenSecrets(), Policy, clock);
    }

    public static SessionRenewal CreateRenewal(TmsDbContext context, TimeProvider clock)
    {
        return new SessionRenewal(context, new SessionStatus(context), CreateAccessTokenIssuer(clock), new RandomRefreshTokenSecrets(), clock);
    }

    public static async Task<TenantMembership> SeedUserAsync(DbContextOptions<TmsDbContext> options)
    {
        CustomerAccount account = new CustomerAccount("Transportes Ana");
        Tenant tenant = new Tenant(account.Id, "TAN010101AB1", "Transportes Ana SA de CV");
        User user = new User(account.Id, Email, "Ana");
        user.SetPasswordHash(new UserPasswordHasher().HashPassword(user, Password));
        TenantMembership membership = new TenantMembership(tenant, user);
        using TmsDbContext context = new TmsDbContext(options, new FixedCurrentTenant(tenant.Id), new SystemCurrentUser(), TimeProvider.System);
        context.Set<CustomerAccount>().Add(account);
        context.Set<Tenant>().Add(tenant);
        context.Set<User>().Add(user);
        context.Set<TenantMembership>().Add(membership);
        await context.SaveChangesAsync();
        return membership;
    }

    public static async Task AddSecondCompanyAsync(DbContextOptions<TmsDbContext> options, TenantMembership membership)
    {
        Tenant tenant = new Tenant(membership.CustomerAccountId, "TAN020202CD2", "Transportes Ana Dos SA de CV");
        using TmsDbContext context = new TmsDbContext(options, new FixedCurrentTenant(tenant.Id), new SystemCurrentUser(), TimeProvider.System);
        User user = await context.Set<User>().SingleAsync(candidate => candidate.Id == membership.UserId);
        context.Set<Tenant>().Add(tenant);
        context.Set<TenantMembership>().Add(new TenantMembership(tenant, user));
        await context.SaveChangesAsync();
    }

    public static async Task DeactivateUserAsync(DbContextOptions<TmsDbContext> options, Guid userId)
    {
        using TmsDbContext context = CreateContext(options);
        User user = await context.Set<User>().SingleAsync(candidate => candidate.Id == userId);
        user.Deactivate();
        await context.SaveChangesAsync();
    }

    public static async Task DeactivateAccountAsync(DbContextOptions<TmsDbContext> options, Guid customerAccountId)
    {
        using TmsDbContext context = CreateContext(options);
        CustomerAccount account = await context.Set<CustomerAccount>().SingleAsync(candidate => candidate.Id == customerAccountId);
        account.Deactivate();
        await context.SaveChangesAsync();
    }

    public static async Task DeactivateTenantAsync(DbContextOptions<TmsDbContext> options, Guid tenantId)
    {
        using TmsDbContext context = CreateContext(options);
        Tenant tenant = await context.Set<Tenant>().SingleAsync(candidate => candidate.Id == tenantId);
        tenant.Deactivate();
        await context.SaveChangesAsync();
    }

    public static async Task DeactivateMembershipAsync(DbContextOptions<TmsDbContext> options, TenantMembership membership)
    {
        using TmsDbContext context = new TmsDbContext(options, new FixedCurrentTenant(membership.TenantId), new SystemCurrentUser(), TimeProvider.System);
        TenantMembership stored = await context.Set<TenantMembership>().SingleAsync(candidate => candidate.Id == membership.Id);
        stored.Deactivate();
        await context.SaveChangesAsync();
    }
}
