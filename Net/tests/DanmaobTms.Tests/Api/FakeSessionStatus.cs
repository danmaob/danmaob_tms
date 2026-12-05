using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Tests.Api;

public sealed class FakeSessionStatus : ISessionStatus
{
    private readonly bool _isActive;

    public FakeSessionStatus(bool isActive)
    {
        _isActive = isActive;
    }

    public Task<bool> IsSessionActiveAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken)
    {
        return Task.FromResult(_isActive);
    }
}
