using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Auditing;

public interface ICompanyAuditLog
{
    public Task<CompanyAuditResult> ListAsync(AuditFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    public Task<CompanyAuditResult> ExportAsync(AuditFilter filter, CancellationToken cancellationToken);
}
