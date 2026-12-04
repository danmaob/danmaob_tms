using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class SessionStatusTests
{
    [Fact]
    public async Task IsSessionActive_ActiveUserCompanyAndAccess_ReturnsTrue()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        SessionStatus status = new SessionStatus(context);
        bool active = await status.IsSessionActiveAsync(membership.UserId, membership.TenantId, CancellationToken.None);
        Assert.True(active);
    }

    [Fact]
    public async Task IsSessionActive_InactiveUser_ReturnsFalse()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await SessionDatabase.DeactivateUserAsync(options, membership.UserId);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        SessionStatus status = new SessionStatus(context);
        bool active = await status.IsSessionActiveAsync(membership.UserId, membership.TenantId, CancellationToken.None);
        Assert.False(active);
    }

    [Fact]
    public async Task IsSessionActive_InactiveAccount_ReturnsFalse()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await SessionDatabase.DeactivateAccountAsync(options, membership.CustomerAccountId);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        SessionStatus status = new SessionStatus(context);
        bool active = await status.IsSessionActiveAsync(membership.UserId, membership.TenantId, CancellationToken.None);
        Assert.False(active);
    }

    [Fact]
    public async Task IsSessionActive_InactiveCompany_ReturnsFalse()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await SessionDatabase.DeactivateTenantAsync(options, membership.TenantId);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        SessionStatus status = new SessionStatus(context);
        bool active = await status.IsSessionActiveAsync(membership.UserId, membership.TenantId, CancellationToken.None);
        Assert.False(active);
    }

    [Fact]
    public async Task IsSessionActive_InactiveAccess_ReturnsFalse()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await SessionDatabase.DeactivateMembershipAsync(options, membership);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        SessionStatus status = new SessionStatus(context);
        bool active = await status.IsSessionActiveAsync(membership.UserId, membership.TenantId, CancellationToken.None);
        Assert.False(active);
    }

    [Fact]
    public async Task IsSessionActive_UnknownUser_ReturnsFalse()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        SessionStatus status = new SessionStatus(context);
        bool active = await status.IsSessionActiveAsync(Guid.Parse("5e6f7a8b-9c0d-4e1f-8a2b-3c4d5e6f7a8b"), membership.TenantId, CancellationToken.None);
        Assert.False(active);
    }

    [Fact]
    public async Task IsSessionActive_OtherCompany_ReturnsFalse()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        SessionStatus status = new SessionStatus(context);
        bool active = await status.IsSessionActiveAsync(membership.UserId, Guid.Parse("6f7a8b9c-0d1e-4f2a-9b3c-4d5e6f7a8b9c"), CancellationToken.None);
        Assert.False(active);
    }
}
