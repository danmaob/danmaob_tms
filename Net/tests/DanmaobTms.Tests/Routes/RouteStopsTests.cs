using System;
using System.Collections.Generic;
using System.Linq;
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

public sealed class RouteStopsTests
{
    private static readonly Guid TenantA = Guid.Parse("3c4d5e6f-7a8b-4c9d-8e0f-2a3b4c5d6e7f");
    private static readonly Guid TenantB = Guid.Parse("4d5e6f7a-8b9c-4d0e-9f1a-3b4c5d6e7f8a");

    [Fact]
    public async Task Replace_ValidStops_SavesThemInOrder()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteStops routeStops = new RouteStops(context, new FixedCurrentTenant(TenantA));
        List<StopInput> stops = [new StopInput(" Gasolinera Queretaro ", 180, 30), new StopInput("Caseta San Luis", 120, 0)];
        StopsCommandResult result = await routeStops.ReplaceAsync(route.Id, stops, CancellationToken.None);
        RouteDetail? detail = result.Detail;
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
        Assert.NotNull(detail);
        Assert.Equal(2, detail.Stops.Count);
        Assert.Equal(1, detail.Stops[0].Position);
        Assert.Equal("Gasolinera Queretaro", detail.Stops[0].Name);
        Assert.Equal(2, detail.Stops[1].Position);
        Assert.Equal(0, detail.Stops[1].DwellMinutes);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        List<RouteStop> stored = await readContext.Set<RouteStop>().OrderBy(candidate => candidate.Position).ToListAsync();
        Assert.Equal(2, stored.Count);
        Assert.Equal("Caseta San Luis", stored[1].Name);
        Assert.Equal(120, stored[1].TravelMinutes);
        Assert.Equal(TenantA, stored[1].TenantId);
    }

    [Fact]
    public async Task Replace_ExistingStops_ReplacesThem()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.SeedStopAsync(options, TenantA, route.Id, 1, "Gasolinera Queretaro");
        await RouteDatabase.SeedStopAsync(options, TenantA, route.Id, 2, "Caseta San Luis");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteStops routeStops = new RouteStops(context, new FixedCurrentTenant(TenantA));
        List<StopInput> stops = [new StopInput("Caseta San Luis", 240, 15)];
        StopsCommandResult result = await routeStops.ReplaceAsync(route.Id, stops, CancellationToken.None);
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        RouteStop stored = await readContext.Set<RouteStop>().SingleAsync();
        Assert.Equal(1, stored.Position);
        Assert.Equal("Caseta San Luis", stored.Name);
        Assert.Equal(240, stored.TravelMinutes);
    }

    [Fact]
    public async Task Replace_EmptyList_RemovesEveryStop()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.SeedStopAsync(options, TenantA, route.Id, 1, "Gasolinera Queretaro");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteStops routeStops = new RouteStops(context, new FixedCurrentTenant(TenantA));
        StopsCommandResult result = await routeStops.ReplaceAsync(route.Id, [], CancellationToken.None);
        RouteDetail? detail = result.Detail;
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
        Assert.NotNull(detail);
        Assert.Empty(detail.Stops);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int stopCount = await readContext.Set<RouteStop>().CountAsync();
        Assert.Equal(0, stopCount);
    }

    [Fact]
    public async Task Replace_MoreThanThirtyStopsWithoutPolicy_ReturnsTooManyStops()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteStops routeStops = new RouteStops(context, new FixedCurrentTenant(TenantA));
        StopsCommandResult result = await routeStops.ReplaceAsync(route.Id, RouteDatabase.CreateStops(31), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.TooManyStops, result.Status);
        Assert.Null(result.Detail);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int stopCount = await readContext.Set<RouteStop>().CountAsync();
        Assert.Equal(0, stopCount);
    }

    [Fact]
    public async Task Replace_ThirtyStopsWithoutPolicy_SavesThem()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteStops routeStops = new RouteStops(context, new FixedCurrentTenant(TenantA));
        StopsCommandResult result = await routeStops.ReplaceAsync(route.Id, RouteDatabase.CreateStops(30), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task Replace_PolicyThatAllowsMoreStops_SavesThem()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.SeedPolicyAsync(options, TenantA, 40);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteStops routeStops = new RouteStops(context, new FixedCurrentTenant(TenantA));
        StopsCommandResult result = await routeStops.ReplaceAsync(route.Id, RouteDatabase.CreateStops(31), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int stopCount = await readContext.Set<RouteStop>().CountAsync();
        Assert.Equal(31, stopCount);
    }

    [Fact]
    public async Task Replace_PolicyThatAllowsFewerStops_ReturnsTooManyStops()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.SeedPolicyAsync(options, TenantA, 2);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteStops routeStops = new RouteStops(context, new FixedCurrentTenant(TenantA));
        StopsCommandResult result = await routeStops.ReplaceAsync(route.Id, RouteDatabase.CreateStops(3), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.TooManyStops, result.Status);
    }

    [Fact]
    public async Task Replace_StopWithoutName_ReturnsInvalidStopAndKeepsTheStops()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.SeedStopAsync(options, TenantA, route.Id, 1, "Gasolinera Queretaro");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteStops routeStops = new RouteStops(context, new FixedCurrentTenant(TenantA));
        List<StopInput> stops = [new StopInput("Caseta San Luis", 120, 0), new StopInput(" ", 60, 0)];
        StopsCommandResult result = await routeStops.ReplaceAsync(route.Id, stops, CancellationToken.None);
        Assert.Equal(RouteCommandStatus.InvalidStop, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        RouteStop stored = await readContext.Set<RouteStop>().SingleAsync();
        Assert.Equal("Gasolinera Queretaro", stored.Name);
    }

    [Fact]
    public async Task Replace_StopWithoutTravelTime_ReturnsInvalidTravelTime()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteStops routeStops = new RouteStops(context, new FixedCurrentTenant(TenantA));
        List<StopInput> stops = [new StopInput("Caseta San Luis", 0, 0)];
        StopsCommandResult result = await routeStops.ReplaceAsync(route.Id, stops, CancellationToken.None);
        Assert.Equal(RouteCommandStatus.InvalidTravelTime, result.Status);
    }

    [Fact]
    public async Task Replace_RouteOfAnotherCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantB, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteStops routeStops = new RouteStops(context, new FixedCurrentTenant(TenantA));
        StopsCommandResult result = await routeStops.ReplaceAsync(route.Id, RouteDatabase.CreateStops(1), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.NotFound, result.Status);
    }
}
