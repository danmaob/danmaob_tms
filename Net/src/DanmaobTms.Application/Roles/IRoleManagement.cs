using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Roles;

public interface IRoleManagement
{
    public Task<IReadOnlyList<RoleSummary>> ListAsync(CancellationToken cancellationToken);

    public Task<RoleCommandResult> CreateAsync(string name, IReadOnlyList<string> permissions, CancellationToken cancellationToken);

    public Task<RoleCommandResult> UpdateAsync(Guid roleId, string name, IReadOnlyList<string> permissions, CancellationToken cancellationToken);

    public Task<RoleCommandStatus> DeleteAsync(Guid roleId, CancellationToken cancellationToken);
}
