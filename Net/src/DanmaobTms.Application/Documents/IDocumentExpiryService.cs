using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Domain.Documents;

namespace DanmaobTms.Application.Documents;

public interface IDocumentExpiryService
{
    public Task<ExpiryPolicySettings> GetPolicyAsync(ExpiringDocumentType documentType, CancellationToken cancellationToken);

    public Task<IReadOnlyList<DocumentExpiry>> ListCurrentAsync(CancellationToken cancellationToken);
}
