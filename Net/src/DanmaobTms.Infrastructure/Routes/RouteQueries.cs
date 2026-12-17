using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Routes;
using DanmaobTms.Domain.Routes;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Routes;

public static class RouteQueries
{
    public static async Task<bool> IsNameTakenAsync(TmsDbContext context, string name, Guid exceptRouteId, CancellationToken cancellationToken)
    {
        return await context.Set<Route>().AnyAsync(candidate => candidate.IsActive && candidate.Name == name && candidate.Id != exceptRouteId, cancellationToken);
    }

    public static async Task<int> FindMaxStopsAsync(TmsDbContext context, CancellationToken cancellationToken)
    {
        RoutePolicy? policy = await context.Set<RoutePolicy>().AsNoTracking().SingleOrDefaultAsync(cancellationToken);
        return policy?.MaxStops ?? RouteRules.DefaultMaxStops;
    }

    public static async Task<List<RouteStop>> LoadStopsAsync(TmsDbContext context, Guid routeId, CancellationToken cancellationToken)
    {
        return await context.Set<RouteStop>().Where(candidate => candidate.RouteId == routeId).OrderBy(candidate => candidate.Position).ToListAsync(cancellationToken);
    }

    public static IQueryable<Route> Search(IQueryable<Route> query, string text)
    {
        return query.Where(candidate => candidate.Name.Contains(text) || candidate.Origin.Contains(text) || candidate.Destination.Contains(text));
    }

    public static RouteSummary ToSummary(Route route)
    {
        return new RouteSummary(route.Id, route.Name, route.Origin, route.Destination, route.DistanceKm, route.DestinationTravelMinutes, route.IsActive);
    }

    public static StopSummary ToStop(RouteStop stop)
    {
        return new StopSummary(stop.Position, stop.Name, stop.TravelMinutes, stop.DwellMinutes);
    }

    public static RouteDetail ToDetail(Route route, List<RouteStop> stops)
    {
        return new RouteDetail(ToSummary(route), stops.Select(ToStop).ToList());
    }
}
