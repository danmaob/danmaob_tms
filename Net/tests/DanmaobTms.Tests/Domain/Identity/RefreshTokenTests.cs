using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class RefreshTokenTests
{
    private static readonly Guid UserA = Guid.Parse("8b9c0d1e-2f3a-4b4c-9d5e-6f7a8b9c0d1e");
    private static readonly Guid TenantA = Guid.Parse("9c0d1e2f-3a4b-4c5d-8e6f-7a8b9c0d1e2f");
    private static readonly Guid FamilyA = Guid.Parse("0d1e2f3a-4b5c-4d6e-9f7a-8b9c0d1e2f3a");
    private static readonly Guid TokenB = Guid.Parse("1e2f3a4b-5c6d-4e7f-8a9b-0c1d2e3f4a5b");
    private static readonly DateTimeOffset CreatedAt = new DateTimeOffset(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ExpiresAt = new DateTimeOffset(2026, 12, 11, 10, 0, 0, TimeSpan.Zero);
    private const string TokenHash = "A1B2C3D4E5F6A7B8C9D0E1F2A3B4C5D6E7F8A9B0C1D2E3F4A5B6C7D8E9F0A1B2";
    private static RefreshToken CreateToken()
    {
        return new RefreshToken(UserA, TenantA, SessionClientType.Web, FamilyA, TokenHash, CreatedAt, ExpiresAt);
    }

    [Fact]
    public void Constructor_ValidValues_KeepsEveryValue()
    {
        RefreshToken token = CreateToken();
        Assert.NotEqual(Guid.Empty, token.Id);
        Assert.Equal(UserA, token.UserId);
        Assert.Equal(TenantA, token.TenantId);
        Assert.Equal(SessionClientType.Web, token.ClientType);
        Assert.Equal(FamilyA, token.FamilyId);
        Assert.Equal(TokenHash, token.TokenHash);
        Assert.Equal(CreatedAt, token.CreatedAt);
        Assert.Equal(ExpiresAt, token.ExpiresAt);
        Assert.Null(token.RevokedAt);
        Assert.Null(token.ReplacedByTokenId);
    }

    [Fact]
    public void SessionClientType_HasOnlyWeb()
    {
        SessionClientType[] values = Enum.GetValues<SessionClientType>();
        SessionClientType value = Assert.Single(values);
        Assert.Equal(1, (int)value);
        Assert.Equal(SessionClientType.Web, value);
    }

    [Fact]
    public void Constructor_EmptyUserId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RefreshToken(Guid.Empty, TenantA, SessionClientType.Web, FamilyA, TokenHash, CreatedAt, ExpiresAt));
        Assert.Equal("userId", exception.ParamName);
        Assert.StartsWith("A refresh token requires a user.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyTenantId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RefreshToken(UserA, Guid.Empty, SessionClientType.Web, FamilyA, TokenHash, CreatedAt, ExpiresAt));
        Assert.Equal("tenantId", exception.ParamName);
        Assert.StartsWith("A refresh token requires a company.", exception.Message);
    }

    [Fact]
    public void Constructor_UndefinedClientType_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RefreshToken(UserA, TenantA, (SessionClientType)0, FamilyA, TokenHash, CreatedAt, ExpiresAt));
        Assert.Equal("clientType", exception.ParamName);
        Assert.StartsWith("A refresh token requires a valid client type.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyFamilyId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RefreshToken(UserA, TenantA, SessionClientType.Web, Guid.Empty, TokenHash, CreatedAt, ExpiresAt));
        Assert.Equal("familyId", exception.ParamName);
        Assert.StartsWith("A refresh token requires a family.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankTokenHash_ThrowsArgumentException(string tokenHash)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RefreshToken(UserA, TenantA, SessionClientType.Web, FamilyA, tokenHash, CreatedAt, ExpiresAt));
        Assert.Equal("tokenHash", exception.ParamName);
        Assert.StartsWith("A refresh token requires a token hash.", exception.Message);
    }

    [Fact]
    public void Constructor_CreatedAtNotUtc_ThrowsArgumentException()
    {
        DateTimeOffset localTime = new DateTimeOffset(2026, 12, 4, 4, 0, 0, TimeSpan.FromHours(-6));
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RefreshToken(UserA, TenantA, SessionClientType.Web, FamilyA, TokenHash, localTime, ExpiresAt));
        Assert.Equal("createdAt", exception.ParamName);
        Assert.StartsWith("A refresh token time must be in UTC.", exception.Message);
    }

    [Fact]
    public void Constructor_ExpiresAtNotUtc_ThrowsArgumentException()
    {
        DateTimeOffset localTime = new DateTimeOffset(2026, 12, 11, 4, 0, 0, TimeSpan.FromHours(-6));
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RefreshToken(UserA, TenantA, SessionClientType.Web, FamilyA, TokenHash, CreatedAt, localTime));
        Assert.Equal("expiresAt", exception.ParamName);
        Assert.StartsWith("A refresh token time must be in UTC.", exception.Message);
    }

    [Fact]
    public void Constructor_ExpiresAtNotAfterCreatedAt_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RefreshToken(UserA, TenantA, SessionClientType.Web, FamilyA, TokenHash, CreatedAt, CreatedAt));
        Assert.Equal("expiresAt", exception.ParamName);
        Assert.StartsWith("A refresh token must expire after it is created.", exception.Message);
    }

    [Fact]
    public void IsActive_BeforeExpiration_ReturnsTrue()
    {
        RefreshToken token = CreateToken();
        Assert.True(token.IsActive(CreatedAt.AddHours(1)));
    }

    [Fact]
    public void IsActive_AtExpiration_ReturnsFalse()
    {
        RefreshToken token = CreateToken();
        Assert.False(token.IsActive(ExpiresAt));
    }

    [Fact]
    public void IsActive_Revoked_ReturnsFalse()
    {
        RefreshToken token = CreateToken();
        token.Revoke(CreatedAt.AddHours(1));
        Assert.False(token.IsActive(CreatedAt.AddHours(2)));
    }

    [Fact]
    public void Revoke_Twice_KeepsFirstTime()
    {
        RefreshToken token = CreateToken();
        token.Revoke(CreatedAt.AddHours(1));
        token.Revoke(CreatedAt.AddHours(2));
        Assert.Equal(CreatedAt.AddHours(1), token.RevokedAt);
    }

    [Fact]
    public void Revoke_TimeNotUtc_ThrowsArgumentException()
    {
        RefreshToken token = CreateToken();
        DateTimeOffset localTime = new DateTimeOffset(2026, 12, 4, 5, 0, 0, TimeSpan.FromHours(-6));
        ArgumentException exception = Assert.Throws<ArgumentException>(() => token.Revoke(localTime));
        Assert.Equal("now", exception.ParamName);
        Assert.StartsWith("A revocation time must be in UTC.", exception.Message);
    }

    [Fact]
    public void ReplaceWith_NewToken_StoresItAndRevokes()
    {
        RefreshToken token = CreateToken();
        token.ReplaceWith(TokenB, CreatedAt.AddHours(1));
        Assert.Equal(TokenB, token.ReplacedByTokenId);
        Assert.Equal(CreatedAt.AddHours(1), token.RevokedAt);
    }

    [Fact]
    public void ReplaceWith_EmptyId_ThrowsArgumentException()
    {
        RefreshToken token = CreateToken();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => token.ReplaceWith(Guid.Empty, CreatedAt.AddHours(1)));
        Assert.Equal("newTokenId", exception.ParamName);
        Assert.StartsWith("A replacement token id cannot be empty.", exception.Message);
    }

    [Fact]
    public void ReplaceWith_Twice_ThrowsInvalidOperationException()
    {
        RefreshToken token = CreateToken();
        token.ReplaceWith(TokenB, CreatedAt.AddHours(1));
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => token.ReplaceWith(FamilyA, CreatedAt.AddHours(2)));
        Assert.Equal("A refresh token can only be replaced once.", exception.Message);
    }
}
