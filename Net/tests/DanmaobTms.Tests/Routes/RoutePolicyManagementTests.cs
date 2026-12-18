using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Routes;
using DanmaobTms.Domain.Routes;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Routes;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Routes;

public sealed class RoutePolicyManagementTests
{
    private static readonly Guid TenantA = Guid.Parse("5e6f7a8b-9c0d-4e1f-8a2b-4c5d6e7f8a9b");

    [Fact]
    public async Task Get_CompanyWithoutPolicy_ReturnsThirtyStops()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoutePolicyManagement routePolicyManagement = new RoutePolicyManagement(context, new FixedCurrentTenant(TenantA));
        RoutePolicySettings settings = await routePolicyManagement.GetAsync(CancellationToken.None);
        Assert.Equal(30, settings.MaxStops);
    }

    [Fact]
    public async Task Get_CompanyWithPolicy_ReturnsItsMax()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RouteDatabase.SeedPolicyAsync(options, TenantA, 12);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoutePolicyManagement routePolicyManagement = new RoutePolicyManagement(context, new FixedCurrentTenant(TenantA));
        RoutePolicySettings settings = await routePolicyManagement.GetAsync(CancellationToken.None);
        Assert.Equal(12, settings.MaxStops);
    }

    [Fact]
    public async Task Update_CompanyWithoutPolicy_CreatesIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoutePolicyManagement routePolicyManagement = new RoutePolicyManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandStatus status = await routePolicyManagement.UpdateAsync(45, CancellationToken.None);
        Assert.Equal(RouteCommandStatus.Succeeded, status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        RoutePolicy stored = await readContext.Set<RoutePolicy>().SingleAsync();
        Assert.Equal(45, stored.MaxStops);
    }

    [Fact]
    public async Task Update_ExistingPolicy_ChangesItsMax()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RouteDatabase.SeedPolicyAsync(options, TenantA, 45);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoutePolicyManagement routePolicyManagement = new RoutePolicyManagement(context, new FixedCurrentTenant(TenantA));
        await routePolicyManagement.UpdateAsync(200, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        RoutePolicy stored = await readContext.Set<RoutePolicy>().SingleAsync();
        Assert.Equal(200, stored.MaxStops);
    }

    [Fact]
    public async Task Update_MaxOutOfRange_ReturnsInvalidMaxStopsAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RoutePolicyManagement routePolicyManagement = new RoutePolicyManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandStatus status = await routePolicyManagement.UpdateAsync(201, CancellationToken.None);
        Assert.Equal(RouteCommandStatus.InvalidMaxStops, status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int policyCount = await readContext.Set<RoutePolicy>().CountAsync();
        Assert.Equal(0, policyCount);
    }
}
