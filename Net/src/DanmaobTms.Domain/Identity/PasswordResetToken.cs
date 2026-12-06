using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class PasswordResetToken : Entity
{
    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? UsedAt { get; private set; }

    public PasswordResetToken(Guid userId, string tokenHash, DateTimeOffset createdAt, DateTimeOffset expiresAt)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A password reset token requires a user.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new ArgumentException("A password reset token requires a token hash.", nameof(tokenHash));
        }

        if (createdAt.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("A password reset token time must be in UTC.", nameof(createdAt));
        }

        if (expiresAt.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("A password reset token time must be in UTC.", nameof(expiresAt));
        }

        if (expiresAt <= createdAt)
        {
            throw new ArgumentException("A password reset token must expire after it is created.", nameof(expiresAt));
        }

        UserId = userId;
        TokenHash = tokenHash;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        UsedAt = null;
    }

    protected PasswordResetToken()
    {
        TokenHash = string.Empty;
    }

    public bool IsUsable(DateTimeOffset now)
    {
        if (UsedAt is not null)
        {
            return false;
        }

        return now < ExpiresAt;
    }

    public void MarkUsed(DateTimeOffset now)
    {
        if (now.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("A use time must be in UTC.", nameof(now));
        }

        if (UsedAt is not null)
        {
            return;
        }

        UsedAt = now;
    }
}
