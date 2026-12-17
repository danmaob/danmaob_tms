using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Routes;

public interface IRouteStops
{
    public Task<StopsCommandResult> ReplaceAsync(Guid routeId, IReadOnlyList<StopInput> stops, CancellationToken cancellationToken);
}
