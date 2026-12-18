using System;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Units;

public interface IUnitDocuments
{
    public Task<UnitDocumentsResult> ListAsync(Guid unitId, CancellationToken cancellationToken);

    public Task<UnitDocumentsResult> RegisterAsync(Guid unitId, DocumentInput input, CancellationToken cancellationToken);
}
