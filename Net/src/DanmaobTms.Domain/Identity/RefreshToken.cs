using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class RefreshToken : Entity
{
    public Guid UserId { get; private set; }

    public Guid TenantId { get; private set; }

    public SessionClientType ClientType { get; private set; }

    public Guid FamilyId { get; private set; }

    public string TokenHash { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public Guid? ReplacedByTokenId { get; private set; }

    public RefreshToken(Guid userId, Guid tenantId, SessionClientType clientType, Guid familyId, string tokenHash, DateTimeOffset createdAt, DateTimeOffset expiresAt)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A refresh token requires a user.", nameof(userId));
        }

        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("A refresh token requires a company.", nameof(tenantId));
        }

        if (Enum.IsDefined(clientType) == false)
        {
            throw new ArgumentException("A refresh token requires a valid client type.", nameof(clientType));
        }

        if (familyId == Guid.Empty)
        {
            throw new ArgumentException("A refresh token requires a family.", nameof(familyId));
        }

        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new ArgumentException("A refresh token requires a token hash.", nameof(tokenHash));
        }

        if (createdAt.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("A refresh token time must be in UTC.", nameof(createdAt));
        }

        if (expiresAt.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("A refresh token time must be in UTC.", nameof(expiresAt));
        }

        if (expiresAt <= createdAt)
        {
            throw new ArgumentException("A refresh token must expire after it is created.", nameof(expiresAt));
        }

        UserId = userId;
        TenantId = tenantId;
        ClientType = clientType;
        FamilyId = familyId;
        TokenHash = tokenHash;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        RevokedAt = null;
        ReplacedByTokenId = null;
    }

    protected RefreshToken()
    {
        TokenHash = string.Empty;
    }

    public bool IsActive(DateTimeOffset now)
    {
        if (RevokedAt is not null)
        {
            return false;
        }

        return now < ExpiresAt;
    }

    public void Revoke(DateTimeOffset now)
    {
        if (now.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("A revocation time must be in UTC.", nameof(now));
        }

        if (RevokedAt is not null)
        {
            return;
        }

        RevokedAt = now;
    }

    public void ReplaceWith(Guid newTokenId, DateTimeOffset now)
    {
        if (newTokenId == Guid.Empty)
        {
            throw new ArgumentException("A replacement token id cannot be empty.", nameof(newTokenId));
        }

        if (ReplacedByTokenId is not null)
        {
            throw new InvalidOperationException("A refresh token can only be replaced once.");
        }

        ReplacedByTokenId = newTokenId;
        Revoke(now);
    }
}
