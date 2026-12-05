using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Tests.Api;

public sealed class FakeSessionRenewal : ISessionRenewal
{
    private readonly SessionTokens? _refreshResult;

    public FakeSessionRenewal(SessionTokens? refreshResult)
    {
        _refreshResult = refreshResult;
    }

    public string? RefreshedToken { get; private set; }

    public string? SignedOutToken { get; private set; }

    public int SignOutCount { get; private set; }

    public Task<SessionTokens?> RefreshAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken)
    {
        RefreshedToken = refreshToken;
        return Task.FromResult(_refreshResult);
    }

    public Task SignOutAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken)
    {
        SignedOutToken = refreshToken;
        SignOutCount = SignOutCount + 1;
        return Task.CompletedTask;
    }

    public Task RevokeUserSessionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
