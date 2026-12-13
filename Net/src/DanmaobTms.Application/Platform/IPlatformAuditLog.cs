using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Platform;

public interface IPlatformAuditLog
{
    public Task<IReadOnlyList<PlatformAuditRecord>> ListAsync(CancellationToken cancellationToken);
}
