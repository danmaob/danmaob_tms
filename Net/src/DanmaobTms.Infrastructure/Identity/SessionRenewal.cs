using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Identity;

public sealed class SessionRenewal : ISessionRenewal
{
    private readonly TmsDbContext _context;
    private readonly ISessionStatus _sessionStatus;
    private readonly IAccessTokenIssuer _accessTokenIssuer;
    private readonly IRefreshTokenSecrets _refreshTokenSecrets;
    private readonly TimeProvider _timeProvider;

    public SessionRenewal(TmsDbContext context, ISessionStatus sessionStatus, IAccessTokenIssuer accessTokenIssuer, IRefreshTokenSecrets refreshTokenSecrets, TimeProvider timeProvider)
    {
        _context = context;
        _sessionStatus = sessionStatus;
        _accessTokenIssuer = accessTokenIssuer;
        _refreshTokenSecrets = refreshTokenSecrets;
        _timeProvider = timeProvider;
    }

    public async Task<SessionTokens?> RefreshAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return null;
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        string tokenHash = _refreshTokenSecrets.ComputeHash(refreshToken);
        RefreshToken? current = await _context.Set<RefreshToken>().SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (current is null)
        {
            return null;
        }

        if (current.ReplacedByTokenId is not null)
        {
            await RevokeFamilyAsync(current.FamilyId, now, cancellationToken);
            _context.Set<SecurityEvent>().Add(new SecurityEvent(SecurityEventType.RefreshTokenReused, current.UserId, current.TenantId, ipAddress, now));
            await _context.SaveChangesAsync(cancellationToken);
            return null;
        }

        if (current.IsActive(now) == false)
        {
            return null;
        }

        bool sessionActive = await _sessionStatus.IsSessionActiveAsync(current.UserId, current.TenantId, cancellationToken);
        if (sessionActive == false)
        {
            await RevokeFamilyAsync(current.FamilyId, now, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return null;
        }

        Guid userId = current.UserId;
        User user = await _context.Set<User>().SingleAsync(candidate => candidate.Id == userId, cancellationToken);
        IssuedAccessToken accessToken = _accessTokenIssuer.Issue(userId, user.CustomerAccountId, current.TenantId);
        RefreshTokenSecret secret = _refreshTokenSecrets.Create();
        RefreshToken replacement = new RefreshToken(current.UserId, current.TenantId, current.ClientType, current.FamilyId, secret.Hash, now, current.ExpiresAt);
        _context.Set<RefreshToken>().Add(replacement);
        current.ReplaceWith(replacement.Id, now);
        await _context.SaveChangesAsync(cancellationToken);
        return new SessionTokens(accessToken.Token, accessToken.ExpiresAt, secret.Value, replacement.ExpiresAt);
    }

    public async Task SignOutAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return;
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        string tokenHash = _refreshTokenSecrets.ComputeHash(refreshToken);
        RefreshToken? current = await _context.Set<RefreshToken>().SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (current is null)
        {
            return;
        }

        await RevokeFamilyAsync(current.FamilyId, now, cancellationToken);
        _context.Set<SecurityEvent>().Add(new SecurityEvent(SecurityEventType.LoggedOut, current.UserId, current.TenantId, ipAddress, now));
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RevokeUserSessionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        DateTimeOffset now = _timeProvider.GetUtcNow();
        List<RefreshToken> userTokens = await _context.Set<RefreshToken>().Where(token => token.UserId == userId && token.RevokedAt == null).ToListAsync(cancellationToken);

        foreach (RefreshToken userToken in userTokens)
        {
            userToken.Revoke(now);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task RevokeFamilyAsync(Guid familyId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        List<RefreshToken> familyTokens = await _context.Set<RefreshToken>().Where(token => token.FamilyId == familyId && token.RevokedAt == null).ToListAsync(cancellationToken);

        foreach (RefreshToken familyToken in familyTokens)
        {
            familyToken.Revoke(now);
        }
    }
}
