using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Branches;

public interface IBranchManagement
{
    public Task<IReadOnlyList<BranchSummary>> ListAsync(CancellationToken cancellationToken);

    public Task<BranchCommandResult> CreateAsync(BranchInput input, CancellationToken cancellationToken);

    public Task<BranchCommandResult> UpdateAsync(Guid branchId, BranchInput input, CancellationToken cancellationToken);

    public Task<BranchCommandResult> DeactivateAsync(Guid branchId, CancellationToken cancellationToken);
}
