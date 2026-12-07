using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Email;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace DanmaobTms.Infrastructure.Identity;

public sealed class PasswordReset : IPasswordReset
{
    private readonly TmsDbContext _context;
    private readonly IUserPasswordHasher _passwordHasher;
    private readonly IRefreshTokenSecrets _tokenSecrets;
    private readonly ISessionRenewal _sessionRenewal;
    private readonly IEmailSender _emailSender;
    private readonly IStringLocalizer _localizer;
    private readonly PasswordResetPolicy _policy;
    private readonly TimeProvider _timeProvider;

    public PasswordReset(TmsDbContext context, IUserPasswordHasher passwordHasher, IRefreshTokenSecrets tokenSecrets, ISessionRenewal sessionRenewal, IEmailSender emailSender, IStringLocalizer localizer, PasswordResetPolicy policy, TimeProvider timeProvider)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenSecrets = tokenSecrets;
        _sessionRenewal = sessionRenewal;
        _emailSender = emailSender;
        _localizer = localizer;
        _policy = policy;
        _timeProvider = timeProvider;
    }

    public async Task RequestAsync(string email, string? ipAddress, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        string normalizedEmail = email.Trim().ToLowerInvariant();
        User? user = await _context.Set<User>().SingleOrDefaultAsync(candidate => candidate.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            return;
        }

        if (user.IsActive == false)
        {
            return;
        }

        Guid userId = user.Id;
        List<PasswordResetToken> pending = await _context.Set<PasswordResetToken>().Where(token => token.UserId == userId && token.UsedAt == null).ToListAsync(cancellationToken);
        foreach (PasswordResetToken previous in pending)
        {
            previous.MarkUsed(now);
        }

        RefreshTokenSecret secret = _tokenSecrets.Create();
        _context.Set<PasswordResetToken>().Add(new PasswordResetToken(userId, secret.Hash, now, now.Add(_policy.TokenLifetime)));
        _context.Set<SecurityEvent>().Add(new SecurityEvent(SecurityEventType.PasswordResetRequested, userId, null, ipAddress, now));
        await _context.SaveChangesAsync(cancellationToken);
        string link = _policy.LinkBaseUrl + "?token=" + secret.Value;
        int minutes = (int)_policy.TokenLifetime.TotalMinutes;
        string subject = _localizer[IdentityMessageKeys.PasswordResetSubject].Value;
        string body = _localizer[IdentityMessageKeys.PasswordResetBody, link, minutes].Value;
        await _emailSender.SendAsync(new EmailMessage(user.Email, subject, body), cancellationToken);
    }

    public async Task<PasswordResetStatus> ConfirmAsync(string token, string newPassword, string? ipAddress, CancellationToken cancellationToken)
    {
        if (PasswordRules.IsValid(newPassword) == false)
        {
            return PasswordResetStatus.InvalidPassword;
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            return PasswordResetStatus.InvalidToken;
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        string tokenHash = _tokenSecrets.ComputeHash(token);
        PasswordResetToken? stored = await _context.Set<PasswordResetToken>().SingleOrDefaultAsync(candidate => candidate.TokenHash == tokenHash, cancellationToken);
        if (stored is null)
        {
            return PasswordResetStatus.InvalidToken;
        }

        if (stored.IsUsable(now) == false)
        {
            return PasswordResetStatus.InvalidToken;
        }

        Guid userId = stored.UserId;
        User user = await _context.Set<User>().SingleAsync(candidate => candidate.Id == userId, cancellationToken);

        if (user.IsActive == false)
        {
            return PasswordResetStatus.InvalidToken;
        }

        user.SetPasswordHash(_passwordHasher.HashPassword(user, newPassword));
        stored.MarkUsed(now);
        _context.Set<SecurityEvent>().Add(new SecurityEvent(SecurityEventType.PasswordReset, userId, null, ipAddress, now));
        await _context.SaveChangesAsync(cancellationToken);
        await _sessionRenewal.RevokeUserSessionsAsync(userId, cancellationToken);
        return PasswordResetStatus.Succeeded;
    }
}
