using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Routes;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Routes;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Routes;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Routes;

public sealed class RouteManagementCreateTests
{
    private static readonly Guid TenantA = Guid.Parse("5a6b7c8d-9e0f-4a1b-8c2d-4e5f6a7b8c9d");
    private static readonly Guid TenantB = Guid.Parse("6b7c8d9e-0f1a-4b2c-9d3e-5f6a7b8c9d0e");

    [Fact]
    public async Task Create_ValidInput_SavesTheNormalizedRoute()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.CreateAsync(new RouteInput(" Irapuato - Laredo ", " Irapuato, Gto. ", "Nuevo Laredo, Tamps.", 860, 120), CancellationToken.None);
        RouteSummary? summary = result.Route;
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
        Assert.NotNull(summary);
        Assert.Equal("Irapuato - Laredo", summary.Name);
        Assert.Equal("Irapuato, Gto.", summary.Origin);
        Assert.Equal(860, summary.DistanceKm);
        Assert.Equal(120, summary.DestinationTravelMinutes);
        Assert.True(summary.IsActive);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Route stored = await readContext.Set<Route>().SingleAsync();
        Assert.Equal(summary.Id, stored.Id);
        Assert.Equal(TenantA, stored.TenantId);
    }

    [Fact]
    public async Task Create_ValidInput_WritesItsAudit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.CreateAsync(RouteDatabase.CreateInput("Irapuato - Laredo"), CancellationToken.None);
        RouteSummary? summary = result.Route;
        Assert.NotNull(summary);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityId == summary.Id);
        Assert.Equal("Route", entry.EntityName);
        Assert.Equal(AuditOperation.Created, entry.Operation);
        Assert.Equal(TenantA, entry.TenantId);
    }

    [Fact]
    public async Task Create_EmptyName_ReturnsInvalidNameAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.CreateAsync(RouteDatabase.CreateInput("   "), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.InvalidName, result.Status);
        Assert.Null(result.Route);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int routeCount = await readContext.Set<Route>().CountAsync();
        Assert.Equal(0, routeCount);
    }

    [Fact]
    public async Task Create_NameOfAnActiveRoute_ReturnsNameTakenAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.CreateAsync(RouteDatabase.CreateInput(" Irapuato - Laredo "), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.NameTaken, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int routeCount = await readContext.Set<Route>().CountAsync();
        Assert.Equal(1, routeCount);
    }

    [Fact]
    public async Task Create_NameOfAnInactiveRoute_SavesTheRoute()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Route route = await RouteDatabase.SeedRouteAsync(options, TenantA, "Irapuato - Laredo");
        await RouteDatabase.DeactivateRouteAsync(options, TenantA, route.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.CreateAsync(RouteDatabase.CreateInput("Irapuato - Laredo"), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task Create_NameOfARouteOfAnotherCompany_SavesTheRoute()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await RouteDatabase.SeedRouteAsync(options, TenantB, "Irapuato - Laredo");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        RouteManagement routeManagement = new RouteManagement(context, new FixedCurrentTenant(TenantA));
        RouteCommandResult result = await routeManagement.CreateAsync(RouteDatabase.CreateInput("Irapuato - Laredo"), CancellationToken.None);
        Assert.Equal(RouteCommandStatus.Succeeded, result.Status);
    }
}
