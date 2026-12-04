using System;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Identity;

public interface ISessionStatus
{
    public Task<bool> IsSessionActiveAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken);
}
