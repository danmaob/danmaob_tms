using System;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Authorization;

public interface IUserPermissions
{
    public Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken);
}
