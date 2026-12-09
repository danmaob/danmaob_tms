using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Platform;

namespace DanmaobTms.Tests.Api;

public sealed class FakePlatformSessionStatus : IPlatformSessionStatus
{
    private readonly bool _isActive;

    public FakePlatformSessionStatus(bool isActive)
    {
        _isActive = isActive;
    }

    public Task<bool> IsActiveAsync(Guid platformAdminId, CancellationToken cancellationToken)
    {
        return Task.FromResult(_isActive);
    }
}
