using System;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Routes;

public interface IRouteManagement
{
    public Task<RouteListResult> ListAsync(string? search, bool includeInactive, int page, int pageSize, CancellationToken cancellationToken);

    public Task<RouteDetail?> GetAsync(Guid routeId, CancellationToken cancellationToken);

    public Task<RouteCommandResult> CreateAsync(RouteInput input, CancellationToken cancellationToken);

    public Task<RouteCommandResult> UpdateAsync(Guid routeId, RouteInput input, CancellationToken cancellationToken);

    public Task<RouteCommandResult> DeactivateAsync(Guid routeId, CancellationToken cancellationToken);

    public Task<RouteCommandResult> ReactivateAsync(Guid routeId, CancellationToken cancellationToken);
}
