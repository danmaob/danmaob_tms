using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Routes;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Routes;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Routes;

public sealed class RouteStops : IRouteStops
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public RouteStops(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<StopsCommandResult> ReplaceAsync(Guid routeId, IReadOnlyList<StopInput> stops, CancellationToken cancellationToken)
    {
        List<StopInput> normalized = stops.Select(RouteInputRules.NormalizeStop).ToList();
        RouteCommandStatus? failure = normalized.Select(RouteInputRules.ValidateStop).FirstOrDefault(candidate => candidate is not null);
        if (failure is not null)
        {
            return new StopsCommandResult(failure.Value, null);
        }

        int maxStops = await RouteQueries.FindMaxStopsAsync(_context, cancellationToken);
        if (normalized.Count > maxStops)
        {
            return new StopsCommandResult(RouteCommandStatus.TooManyStops, null);
        }

        Route? route = await _context.Set<Route>().SingleOrDefaultAsync(candidate => candidate.Id == routeId, cancellationToken);
        if (route is null)
        {
            return new StopsCommandResult(RouteCommandStatus.NotFound, null);
        }

        List<RouteStop> current = await RouteQueries.LoadStopsAsync(_context, routeId, cancellationToken);
        _context.Set<RouteStop>().RemoveRange(current);
        List<RouteStop> created = normalized.Select((stop, index) => new RouteStop(_currentTenant.TenantId, routeId, index + 1, stop.Name, stop.TravelMinutes, stop.DwellMinutes)).ToList();
        _context.Set<RouteStop>().AddRange(created);
        await _context.SaveChangesAsync(cancellationToken);
        return new StopsCommandResult(RouteCommandStatus.Succeeded, RouteQueries.ToDetail(route, created));
    }
}
