using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Authorization;

namespace DanmaobTms.Tests.Authorization;

public sealed class FakeUserPermissions : IUserPermissions

{
    private readonly bool _allowed;

    public FakeUserPermissions(bool allowed)
    {
        _allowed = allowed;
    }

    public int Calls { get; private set; }

    public Guid? LastUserId { get; private set; }

    public string? LastPermission { get; private set; }

    public Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken)
    {
        Calls = Calls + 1;
        LastUserId = userId;
        LastPermission = permission;
        return Task.FromResult(_allowed);
    }
}
