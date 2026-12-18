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

public sealed class RouteManagementStateTests
{
    private static readonly Guid TenantA = Guid.Parse("1a2b3c4d-5e6f-4a7b-8c8d-0e1f2a3b4c5d");
    private static readonly Guid TenantB = Guid.Parse("2b3c4d5e-6f7a-4b8c-9d9e-1f2a3b4c5d6e");

    [Fact]
    public async Task Get_RouteWithStops_ReturnsThemInOrder()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.SeedStopAsync(options, TenantA, route.Id, 2, "Caseta San Luis");
        await RouteDatabase.SeedStopAsync(options, TenantA, route.Id, 1, "Gasolinera Queretaro");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteDetail? detail = await routeManagement.GetAsync(route.Id, CancellationToken.None);
        Assert.NotNull(detail);
        Assert.Equal("Irapuato - Laredo", detail.Route.Name);
        Assert.Equal(2, detail.Stops.Count);
        Assert.Equal(1, detail.Stops[0].Position);
        Assert.Equal("Gasolinera Queretaro", detail.Stops[0].Name);
        Assert.Equal(60, detail.Stops[0].TravelMinutes);
        Assert.Equal(30, detail.Stops[0].DwellMinutes);
        Assert.Equal("Caseta San Luis", detail.Stops[1].Name);
    }

    [Fact]
    public async Task Get_RouteOfAnotherCompany_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantB, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteDetail? detail = await routeManagement.GetAsync(route.Id, CancellationToken.None);
        Assert.Null(detail);
    }

    [Fact]
    public async Task Deactivate_RouteWithStops_KeepsTheRouteAndItsStops()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.SeedStopAsync(options, TenantA, route.Id, 1, "Gasolinera Queretaro");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.DeactivateAsync(route.Id, CancellationToken.None);
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Route stored = await readContext.Set<Route>().SingleAsync(candidate => candidate.Id == route.Id);
        int stopCount = await readContext.Set<RouteStop>().CountAsync(candidate => candidate.RouteId == route.Id);
        Assert.False(stored.IsActive);
        Assert.Equal(1, stopCount);
    }

    [Fact]
    public async Task Deactivate_UnknownRoute_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.DeactivateAsync(Guid.NewGuid(), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task Reactivate_InactiveRoute_ActivatesIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.DeactivateRouteAsync(options, TenantA, route.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.ReactivateAsync(route.Id, CancellationToken.None);
        RouteSummary? summary = result.Route;
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
        Assert.NotNull(summary);
        Assert.True(summary.IsActive);
    }

    [Fact]
    public async Task Reactivate_NameTakenByAnActiveRoute_ReturnsNameTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.DeactivateRouteAsync(options, TenantA, route.Id);
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.ReactivateAsync(route.Id, CancellationToken.None);
        Assert.Equal(RouteCommandStatus.NameTaken, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Route stored = await readContext.Set<Route>().SingleAsync(candidate => candidate.Id == route.Id);
        Assert.False(stored.IsActive);
    }
}
