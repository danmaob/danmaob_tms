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

public sealed class PasswordSignIn : IPasswordSignIn
{
    private readonly TmsDbContext _context;
    private readonly IUserPasswordHasher _passwordHasher;
    private readonly IAccessTokenIssuer _accessTokenIssuer;
    private readonly IRefreshTokenSecrets _refreshTokenSecrets;
    private readonly SessionPolicy _policy;
    private readonly TimeProvider _timeProvider;

    public PasswordSignIn(TmsDbContext context, IUserPasswordHasher passwordHasher, IAccessTokenIssuer accessTokenIssuer, IRefreshTokenSecrets refreshTokenSecrets, SessionPolicy policy, TimeProvider timeProvider)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _accessTokenIssuer = accessTokenIssuer;
        _refreshTokenSecrets = refreshTokenSecrets;
        _policy = policy;
        _timeProvider = timeProvider;
    }

    public async Task<PasswordSignInResult> SignInAsync(string email, string password, string? ipAddress, CancellationToken cancellationToken)
    {
        DateTimeOffset now = _timeProvider.GetUtcNow();
        if (string.IsNullOrWhiteSpace(email))
        {
            return await FailAsync(null, ipAddress, now, cancellationToken);
        }

        if (string.IsNullOrEmpty(password))
        {
            return await FailAsync(null, ipAddress, now, cancellationToken);
        }

        string normalizedEmail = email.Trim().ToLowerInvariant();
        User? user = await _context.Set<User>().SingleOrDefaultAsync(candidate => candidate.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            return await FailAsync(null, ipAddress, now, cancellationToken);
        }

        string? passwordHash = user.PasswordHash;
        if (user.IsActive == false)
        {
            return await FailAsync(user.Id, ipAddress, now, cancellationToken);
        }

        if (passwordHash is null)
        {
            return await FailAsync(user.Id, ipAddress, now, cancellationToken);
        }

        if (user.IsLockedOut(now))
        {
            return await FailAsync(user.Id, ipAddress, now, cancellationToken);
        }

        PasswordCheck check = _passwordHasher.VerifyPassword(user, passwordHash, password);
        if (check == PasswordCheck.Failed)
        {
            return await FailPasswordAsync(user, ipAddress, now, cancellationToken);
        }

        Guid userId = user.Id;
        Guid customerAccountId = user.CustomerAccountId;
        bool accountActive = await _context.Set<CustomerAccount>().AnyAsync(account => account.Id == customerAccountId && account.IsActive, cancellationToken);
        List<Guid> activeTenantIds = await _context.Set<Tenant>().Where(tenant => tenant.CustomerAccountId == customerAccountId && tenant.IsActive).Select(tenant => tenant.Id).ToListAsync(cancellationToken);
        List<Guid> tenantIds = await _context.Set<TenantMembership>().IgnoreQueryFilters().Where(membership => membership.UserId == userId && membership.IsActive && activeTenantIds.Contains(membership.TenantId)).Select(membership => membership.TenantId).ToListAsync(cancellationToken);
        if (accountActive == false)
        {
            return await FailAsync(userId, ipAddress, now, cancellationToken);
        }

        if (tenantIds.Count == 0)
        {
            return await FailAsync(userId, ipAddress, now, cancellationToken);
        }

        if (tenantIds.Count > 1)
        {
            return new PasswordSignInResult(PasswordSignInStatus.CompanySelectionRequired, null);
        }

        if (check == PasswordCheck.SucceededRehashNeeded)
        {
            user.SetPasswordHash(_passwordHasher.HashPassword(user, password));
        }

        user.RegisterSuccessfulLogin();
        Guid tenantId = tenantIds[0];
        IssuedAccessToken accessToken = _accessTokenIssuer.Issue(userId, customerAccountId, tenantId);
        RefreshTokenSecret secret = _refreshTokenSecrets.Create();
        RefreshToken refreshToken = new RefreshToken(userId, tenantId, SessionClientType.Web, Guid.NewGuid(), secret.Hash, now, now.Add(_policy.RefreshTokenLifetime));
        _context.Set<RefreshToken>().Add(refreshToken);
        _context.Set<SecurityEvent>().Add(new SecurityEvent(SecurityEventType.LoginSucceeded, userId, tenantId, ipAddress, now));
        await _context.SaveChangesAsync(cancellationToken);
        SessionTokens tokens = new SessionTokens(accessToken.Token, accessToken.ExpiresAt, secret.Value, refreshToken.ExpiresAt);
        return new PasswordSignInResult(PasswordSignInStatus.Succeeded, tokens);
    }

    private async Task<PasswordSignInResult> FailPasswordAsync(User user, string? ipAddress, DateTimeOffset now, CancellationToken cancellationToken)
    {
        user.RegisterFailedLogin(now, _policy.MaxFailedLoginAttempts, _policy.LockoutDuration);
        if (user.IsLockedOut(now))
        {
            _context.Set<SecurityEvent>().Add(new SecurityEvent(SecurityEventType.LockedOut, user.Id, null, ipAddress, now));
        }

        return await FailAsync(user.Id, ipAddress, now, cancellationToken);
    }

    private async Task<PasswordSignInResult> FailAsync(Guid? userId, string? ipAddress, DateTimeOffset now, CancellationToken cancellationToken)
    {
        _context.Set<SecurityEvent>().Add(new SecurityEvent(SecurityEventType.LoginFailed, userId, null, ipAddress, now));
        await _context.SaveChangesAsync(cancellationToken);
        return new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null);
    }
}
