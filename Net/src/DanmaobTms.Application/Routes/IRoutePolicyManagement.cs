using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Routes;

public interface IRoutePolicyManagement
{
    public Task<RoutePolicySettings> GetAsync(CancellationToken cancellationToken);

    public Task<RouteCommandStatus> UpdateAsync(int maxStops, CancellationToken cancellationToken);
}
