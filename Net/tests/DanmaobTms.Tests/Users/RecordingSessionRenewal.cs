using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Tests.Users;

public sealed class RecordingSessionRenewal : ISessionRenewal
{
    public List<Guid> RevokedUserIds { get; } = new List<Guid>();

    public Task<SessionTokens?> RefreshAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken)
    {
        return Task.FromResult<SessionTokens?>(null);
    }

    public Task SignOutAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public Task RevokeUserSessionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        RevokedUserIds.Add(userId);
        return Task.CompletedTask;
    }
}
