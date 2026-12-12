using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Domain.Branches;

namespace DanmaobTms.Application.Branches;

public interface IFolioAssigner
{
    public Task<FolioResult?> TakeAsync(Guid branchId, DocumentType documentType, CancellationToken cancellationToken);
}
