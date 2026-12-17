using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DanmaobTms.Application.Routes;
using DanmaobTms.Domain.Routes;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Routes;

public static class RouteDatabase
{
    public static async Task<Route> SeedRouteAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, string name)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        Route route = new Route(tenantId, name, "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 120);
        context.Set<Route>().Add(route);
        await context.SaveChangesAsync();
        return route;
    }

    public static async Task DeactivateRouteAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, Guid routeId)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        Route route = await context.Set<Route>().SingleAsync(candidate => candidate.Id == routeId);
        route.Deactivate();
        await context.SaveChangesAsync();
    }

    public static async Task SeedStopAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, Guid routeId, int position, string name)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        context.Set<RouteStop>().Add(new RouteStop(tenantId, routeId, position, name, 60, 30));
        await context.SaveChangesAsync();
    }

    public static async Task SeedPolicyAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, int maxStops)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        context.Set<RoutePolicy>().Add(new RoutePolicy(tenantId, maxStops));
        await context.SaveChangesAsync();
    }

    public static RouteInput CreateInput(string name)
    {
        return new RouteInput(name, "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 120);
    }

    public static List<StopInput> CreateStops(int count)
    {
        return Enumerable.Range(1, count).Select(number => new StopInput("Parada " + number, 60, 15)).ToList();
    }
}
