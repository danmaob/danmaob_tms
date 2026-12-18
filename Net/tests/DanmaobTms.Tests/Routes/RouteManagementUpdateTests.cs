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

public sealed class RouteManagementUpdateTests
{
    private static readonly Guid TenantA = Guid.Parse("7c8d9e0f-1a2b-4c3d-8e4f-6a7b8c9d0e1f");
    private static readonly Guid TenantB = Guid.Parse("8d9e0f1a-2b3c-4d4e-9f5a-7b8c9d0e1f2a");

    [Fact]
    public async Task Update_ValidInput_ChangesTheRoute()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.UpdateAsync(route.Id, new RouteInput("Celaya - Laredo", "Celaya, Gto.", " Laredo, Tamps. ", null, 90), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Route stored = await readContext.Set<Route>().SingleAsync(candidate => candidate.Id == route.Id);
        Assert.Equal("Celaya - Laredo", stored.Name);
        Assert.Equal("Laredo, Tamps.", stored.Destination);
        Assert.Null(stored.DistanceKm);
        Assert.Equal(90, stored.DestinationTravelMinutes);
    }

    [Fact]
    public async Task Update_SameName_KeepsIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.UpdateAsync(route.Id, RouteDatabase.CreateInput("Irapuato - Laredo"), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task Update_NameOfAnotherActiveRoute_ReturnsNameTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Celaya - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.UpdateAsync(route.Id, RouteDatabase.CreateInput("Celaya - Laredo"), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.NameTaken, result.Status);
        Assert.Null(result.Route);
    }

    [Fact]
    public async Task Update_RouteOfAnotherCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantB, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.UpdateAsync(route.Id, RouteDatabase.CreateInput("Celaya - Laredo"), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task Update_ZeroDistance_ReturnsInvalidDistance()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.UpdateAsync(route.Id, new RouteInput("Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 0, 120), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.InvalidDistance, result.Status);
    }
}
