using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class PlatformSessionStatusTests
{
    private static readonly Guid UnknownAdminId = Guid.Parse("6d7e8f9a-0b1c-4d2e-9f3a-4b5c6d7e8f9a");

    [Fact]
    public async Task IsActive_ActiveAdmin_ReturnsTrue()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        PlatformAdmin admin = await PlatformSignInDatabase.SeedAdminAsync(options);
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSessionStatus status = new PlatformSessionStatus(context);
        bool active = await status.IsActiveAsync(admin.Id, CancellationToken.None);
        Assert.True(active);
    }

    [Fact]
    public async Task IsActive_DeactivatedAdmin_ReturnsFalse()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        PlatformAdmin admin = await PlatformSignInDatabase.SeedAdminAsync(options);
        await PlatformSignInDatabase.DeactivateAdminAsync(options, admin.Id);
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSessionStatus status = new PlatformSessionStatus(context);
        bool active = await status.IsActiveAsync(admin.Id, CancellationToken.None);
        Assert.False(active);
    }

    [Fact]
    public async Task IsActive_UnknownAdmin_ReturnsFalse()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminAsync(options);
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSessionStatus status = new PlatformSessionStatus(context);
        bool active = await status.IsActiveAsync(UnknownAdminId, CancellationToken.None);
        Assert.False(active);
    }
}
