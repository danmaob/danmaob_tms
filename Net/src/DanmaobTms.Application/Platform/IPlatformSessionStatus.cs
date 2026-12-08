using System;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Platform;

public interface IPlatformSessionStatus
{
    public Task<bool> IsActiveAsync(Guid platformAdminId, CancellationToken cancellationToken);
}
