using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Routes;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Routes;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Routes;

public sealed class RoutePolicyManagement : IRoutePolicyManagement
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public RoutePolicyManagement(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<RoutePolicySettings> GetAsync(CancellationToken cancellationToken)
    {
        int maxStops = await RouteQueries.FindMaxStopsAsync(_context, cancellationToken);
        return new RoutePolicySettings(maxStops);
    }

    public async Task<RouteCommandStatus> UpdateAsync(int maxStops, CancellationToken cancellationToken)
    {
        if (RouteRules.IsValidMaxStops(maxStops) == false)
        {
            return RouteCommandStatus.InvalidMaxStops;
        }

        RoutePolicy? policy = await _context.Set<RoutePolicy>().SingleOrDefaultAsync(cancellationToken);
        if (policy is null)
        {
            _context.Set<RoutePolicy>().Add(new RoutePolicy(_currentTenant.TenantId, maxStops));
        }
        if (policy is not null)
        {
            policy.ChangeMaxStops(maxStops);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return RouteCommandStatus.Succeeded;
    }
}
