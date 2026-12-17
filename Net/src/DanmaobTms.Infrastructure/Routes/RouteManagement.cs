using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Routes;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Routes;
using DanmaobTms.Infrastructure.Auditing;
using DanmaobTms.Infrastructure.Branches;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Routes;

public sealed class RouteManagement : IRouteManagement
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public RouteManagement(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<RouteListResult> ListAsync(string? search, bool includeInactive, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (AuditQueryRules.IsValidPage(page, pageSize) == false)
        {
            return new RouteListResult(RouteCommandStatus.InvalidPage, new RoutePage(page, pageSize, 0, []));
        }

        IQueryable<Route> query = _context.Set<Route>().AsNoTracking();

        if (includeInactive == false)
        {
            query = query.Where(candidate => candidate.IsActive);
        }

        if (BranchInputRules.Clean(search) is string text)
        {
            query = RouteQueries.Search(query, text);
        }

        int totalCount = await query.CountAsync(cancellationToken);

        List<Route> routes = await query.OrderBy(candidate => candidate.Name).ThenBy(candidate => candidate.Id).Skip(AuditQueryRules.SkipCount(page, pageSize)).Take(pageSize).ToListAsync(cancellationToken);

        List<RouteSummary> items = routes.Select(RouteQueries.ToSummary).ToList();

        return new RouteListResult(RouteCommandStatus.Succeeded, new RoutePage(page, pageSize, totalCount, items));
    }

    public async Task<RouteDetail?> GetAsync(Guid routeId, CancellationToken cancellationToken)
    {
        Route? route = await FindAsync(routeId, cancellationToken);

        if (route is null)
        {
            return null;
        }

        List<RouteStop> stops = await RouteQueries.LoadStopsAsync(_context, routeId, cancellationToken);

        return RouteQueries.ToDetail(route, stops);
    }

    public async Task<RouteCommandResult> CreateAsync(RouteInput input, CancellationToken cancellationToken)
    {
        RouteInput normalized = RouteInputRules.Normalize(input);

        RouteCommandStatus? failure = RouteInputRules.Validate(normalized);

        if (failure is not null)
        {
            return new RouteCommandResult(failure.Value, null);
        }

        if (await RouteQueries.IsNameTakenAsync(_context, normalized.Name, Guid.Empty, cancellationToken))
        {
            return new RouteCommandResult(RouteCommandStatus.NameTaken, null);
        }

        Route route = new Route(_currentTenant.TenantId, normalized.Name, normalized.Origin, normalized.Destination, normalized.DistanceKm, normalized.DestinationTravelMinutes);

        _context.Set<Route>().Add(route);

        await _context.SaveChangesAsync(cancellationToken);

        return new RouteCommandResult(RouteCommandStatus.Succeeded, RouteQueries.ToSummary(route));
    }

    public async Task<RouteCommandResult> UpdateAsync(Guid routeId, RouteInput input, CancellationToken cancellationToken)
    {
        RouteInput normalized = RouteInputRules.Normalize(input);

        RouteCommandStatus? failure = RouteInputRules.Validate(normalized);

        if (failure is not null)
        {
            return new RouteCommandResult(failure.Value, null);
        }

        Route? route = await FindAsync(routeId, cancellationToken);

        if (route is null)
        {
            return new RouteCommandResult(RouteCommandStatus.NotFound, null);
        }

        if (route.IsActive && await RouteQueries.IsNameTakenAsync(_context, normalized.Name, routeId, cancellationToken))
        {
            return new RouteCommandResult(RouteCommandStatus.NameTaken, null);
        }

        route.Update(normalized.Name, normalized.Origin, normalized.Destination, normalized.DistanceKm, normalized.DestinationTravelMinutes);

        await _context.SaveChangesAsync(cancellationToken);

        return new RouteCommandResult(RouteCommandStatus.Succeeded, RouteQueries.ToSummary(route));
    }

    public async Task<RouteCommandResult> DeactivateAsync(Guid routeId, CancellationToken cancellationToken)
    {
        Route? route = await FindAsync(routeId, cancellationToken);

        if (route is null)
        {
            return new RouteCommandResult(RouteCommandStatus.NotFound, null);
        }

        route.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return new RouteCommandResult(RouteCommandStatus.Succeeded, RouteQueries.ToSummary(route));
    }

    public async Task<RouteCommandResult> ReactivateAsync(Guid routeId, CancellationToken cancellationToken)
    {
        Route? route = await FindAsync(routeId, cancellationToken);

        if (route is null)
        {
            return new RouteCommandResult(RouteCommandStatus.NotFound, null);
        }

        if (await RouteQueries.IsNameTakenAsync(_context, route.Name, routeId, cancellationToken))
        {
            return new RouteCommandResult(RouteCommandStatus.NameTaken, null);
        }

        route.Reactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return new RouteCommandResult(RouteCommandStatus.Succeeded, RouteQueries.ToSummary(route));
    }

    private async Task<Route?> FindAsync(Guid routeId, CancellationToken cancellationToken)
    {
        return await _context.Set<Route>().SingleOrDefaultAsync(candidate => candidate.Id == routeId, cancellationToken);
    }
}
