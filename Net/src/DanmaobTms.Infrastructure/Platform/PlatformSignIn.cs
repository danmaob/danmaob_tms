using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Platform;

public sealed class PlatformSignIn : IPlatformSignIn
{
    private readonly TmsDbContext _context;
    private readonly IPlatformAdminPasswordHasher _passwordHasher;
    private readonly IPlatformAccessTokenIssuer _accessTokenIssuer;
    private readonly PlatformSignInPolicy _policy;
    private readonly TimeProvider _timeProvider;

    public PlatformSignIn(TmsDbContext context, IPlatformAdminPasswordHasher passwordHasher, IPlatformAccessTokenIssuer accessTokenIssuer, PlatformSignInPolicy policy, TimeProvider timeProvider)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _accessTokenIssuer = accessTokenIssuer;
        _policy = policy;
        _timeProvider = timeProvider;
    }

    public async Task<PlatformSignInResult> SignInAsync(string email, string password, string? ipAddress, CancellationToken cancellationToken)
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
        PlatformAdmin? admin = await _context.Set<PlatformAdmin>().SingleOrDefaultAsync(candidate => candidate.Email == normalizedEmail, cancellationToken);
        if (admin is null)
        {
            return await FailAsync(null, ipAddress, now, cancellationToken);
        }

        string? passwordHash = admin.PasswordHash;
        if (admin.IsActive == false)
        {
            return await FailAsync(admin.Id, ipAddress, now, cancellationToken);
        }

        if (passwordHash is null)
        {
            return await FailAsync(admin.Id, ipAddress, now, cancellationToken);
        }

        if (admin.IsLockedOut(now))
        {
            return await FailAsync(admin.Id, ipAddress, now, cancellationToken);
        }

        PasswordCheck check = _passwordHasher.VerifyPassword(admin, passwordHash, password);
        if (check == PasswordCheck.Failed)
        {
            return await FailPasswordAsync(admin, ipAddress, now, cancellationToken);
        }

        if (check == PasswordCheck.SucceededRehashNeeded)
        {
            admin.SetPasswordHash(_passwordHasher.HashPassword(admin, password));
        }

        admin.RegisterSuccessfulLogin();
        IssuedAccessToken accessToken = _accessTokenIssuer.Issue(admin.Id);
        _context.Set<PlatformSecurityEvent>().Add(new PlatformSecurityEvent(PlatformSecurityEventType.LoginSucceeded, admin.Id, ipAddress, now));
        await _context.SaveChangesAsync(cancellationToken);
        return new PlatformSignInResult(PlatformSignInStatus.Succeeded, accessToken);
    }

    private async Task<PlatformSignInResult> FailPasswordAsync(PlatformAdmin admin, string? ipAddress, DateTimeOffset now, CancellationToken cancellationToken)
    {
        admin.RegisterFailedLogin(now, _policy.MaxFailedLoginAttempts, _policy.LockoutDuration);
        if (admin.IsLockedOut(now))
        {
            _context.Set<PlatformSecurityEvent>().Add(new PlatformSecurityEvent(PlatformSecurityEventType.LockedOut, admin.Id, ipAddress, now));
        }
        return await FailAsync(admin.Id, ipAddress, now, cancellationToken);
    }

    private async Task<PlatformSignInResult> FailAsync(Guid? platformAdminId, string? ipAddress, DateTimeOffset now, CancellationToken cancellationToken)
    {
        _context.Set<PlatformSecurityEvent>().Add(new PlatformSecurityEvent(PlatformSecurityEventType.LoginFailed, platformAdminId, ipAddress, now));
        await _context.SaveChangesAsync(cancellationToken);
        return new PlatformSignInResult(PlatformSignInStatus.InvalidCredentials, null);
    }
}
