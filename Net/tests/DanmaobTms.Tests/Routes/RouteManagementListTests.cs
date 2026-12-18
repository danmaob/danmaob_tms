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

public sealed class RouteManagementListTests
{
    private static readonly Guid TenantA = Guid.Parse("9e0f1a2b-3c4d-4e5f-8a6b-8c9d0e1f2a3b");
    private static readonly Guid TenantB = Guid.Parse("0f1a2b3c-4d5e-4f6a-9b7c-9d0e1f2a3b4c");

    [Fact]
    public async Task List_DefaultFilter_ReturnsTheActiveRoutesByName()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Bajio - Monterrey");
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Altamira - Celaya");
        Route inactive = await RouteDatabase.SeedRouteAsync(options, TenantA, "Celaya - Laredo");
        await RouteDatabase.DeactivateRouteAsync(options, TenantA, inactive.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteListResult result = await routeManagement.ListAsync(null, false, 1, 100, CancellationToken.None);
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.Equal(2, result.Page.Items.Count);
        Assert.Equal("Altamira - Celaya", result.Page.Items[0].Name);
        Assert.Equal("Bajio - Monterrey", result.Page.Items[1].Name);
    }

    [Fact]
    public async Task List_IncludeInactive_ReturnsEveryRoute()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Bajio - Monterrey");
        Route inactive = await RouteDatabase.SeedRouteAsync(options, TenantA, "Celaya - Laredo");
        await RouteDatabase.DeactivateRouteAsync(options, TenantA, inactive.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteListResult result = await routeManagement.ListAsync(null, true, 1, 100, CancellationToken.None);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.False(result.Page.Items[1].IsActive);
    }

    [Fact]
    public async Task List_SearchByName_ReturnsTheMatchingRoute()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Bajio - Monterrey");
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Altamira - Celaya");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteListResult result = await routeManagement.ListAsync(" Monterrey ", false, 1, 100, CancellationToken.None);
        Assert.Equal(1, result.Page.TotalCount);
        Assert.Equal("Bajio - Monterrey", result.Page.Items[0].Name);
    }

    [Fact]
    public async Task List_SearchByDestination_ReturnsEveryActiveRoute()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Bajio - Monterrey");
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Altamira - Celaya");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteListResult result = await routeManagement.ListAsync("Nuevo Laredo", false, 1, 100, CancellationToken.None);
        Assert.Equal(2, result.Page.TotalCount);
    }

    [Fact]
    public async Task List_SecondPage_SkipsTheFirstRoutes()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Bajio - Monterrey");
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Altamira - Celaya");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteListResult result = await routeManagement.ListAsync(null, false, 2, 1, CancellationToken.None);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.Single(result.Page.Items);
        Assert.Equal("Bajio - Monterrey", result.Page.Items[0].Name);
    }

    [Fact]
    public async Task List_PageZero_ReturnsInvalidPage()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteListResult result = await routeManagement.ListAsync(null, false, 0, 100, CancellationToken.None);
        Assert.Equal(RouteCommandStatus.InvalidPage, result.Status);
        Assert.Empty(result.Page.Items);
    }

    [Fact]
    public async Task List_RoutesOfAnotherCompany_AreNotListed()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RouteDatabase.SeedRouteAsync(options, TenantB, "Bajio - Monterrey");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteListResult result = await routeManagement.ListAsync(null, true, 1, 100, CancellationToken.None);
        Assert.Equal(0, result.Page.TotalCount);
    }
}
