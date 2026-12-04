using System;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Identity;

public interface ISessionRenewal
{
    public Task<SessionTokens?> RefreshAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken);
    public Task SignOutAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken);
    public Task RevokeUserSessionsAsync(Guid userId, CancellationToken cancellationToken);
}
