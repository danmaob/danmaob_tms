using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Auditing;

public interface ICompanySecurityLog
{
    public Task<SecurityEventResult> ListAsync(SecurityEventFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    public Task<SecurityEventResult> ExportAsync(SecurityEventFilter filter, CancellationToken cancellationToken);
}
