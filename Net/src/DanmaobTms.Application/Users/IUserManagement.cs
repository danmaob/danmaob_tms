using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Users;

public interface IUserManagement
{
    public Task<IReadOnlyList<UserSummary>> ListAsync(CancellationToken cancellationToken);

    public Task<UserCommandResult> CreateAsync(string email, string displayName, IReadOnlyList<Guid> roleIds, string? ipAddress, CancellationToken cancellationToken);

    public Task<UserCommandResult> UpdateAsync(Guid userId, string displayName, IReadOnlyList<Guid> roleIds, CancellationToken cancellationToken);

    public Task<UserCommandStatus> DeactivateAsync(Guid userId, CancellationToken cancellationToken);

    public Task<UserCommandStatus> ReactivateAsync(Guid userId, CancellationToken cancellationToken);
}
