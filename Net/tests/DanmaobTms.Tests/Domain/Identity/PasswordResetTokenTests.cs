using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class PasswordResetTokenTests
{
    private static readonly Guid UserA = Guid.Parse("4b5c6d7e-8f9a-4b0c-9d1e-2f3a4b5c6d7e");
    private static readonly DateTimeOffset CreatedAt = new DateTimeOffset(2026, 12, 5, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ExpiresAt = new DateTimeOffset(2026, 12, 5, 10, 30, 0, TimeSpan.Zero);
    private const string TokenHash = "B1C2D3E4F5A6B7C8D9E0F1A2B3C4D5E6F7A8B9C0D1E2F3A4B5C6D7E8F9A0B1C2";

    private static PasswordResetToken CreateToken()
    {
        return new PasswordResetToken(UserA, TokenHash, CreatedAt, ExpiresAt);
    }

    [Fact]
    public void Constructor_ValidValues_KeepsEveryValue()
    {
        PasswordResetToken token = CreateToken();
        Assert.NotEqual(Guid.Empty, token.Id);
        Assert.Equal(UserA, token.UserId);
        Assert.Equal(TokenHash, token.TokenHash);
        Assert.Equal(CreatedAt, token.CreatedAt);
        Assert.Equal(ExpiresAt, token.ExpiresAt);
        Assert.Null(token.UsedAt);
    }

    [Fact]
    public void Constructor_EmptyUserId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PasswordResetToken(Guid.Empty, TokenHash, CreatedAt, ExpiresAt));
        Assert.Equal("userId", exception.ParamName);
        Assert.StartsWith("A password reset token requires a user.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankTokenHash_ThrowsArgumentException(string tokenHash)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PasswordResetToken(UserA, tokenHash, CreatedAt, ExpiresAt));
        Assert.Equal("tokenHash", exception.ParamName);
        Assert.StartsWith("A password reset token requires a token hash.", exception.Message);
    }

    [Fact]
    public void Constructor_CreatedAtNotUtc_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PasswordResetToken(UserA, TokenHash, new DateTimeOffset(2026, 12, 5, 4, 0, 0, TimeSpan.FromHours(-6)), ExpiresAt));
        Assert.Equal("createdAt", exception.ParamName);
        Assert.StartsWith("A password reset token time must be in UTC.", exception.Message);
    }

    [Fact]
    public void Constructor_ExpiresAtNotUtc_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PasswordResetToken(UserA, TokenHash, CreatedAt, new DateTimeOffset(2026, 12, 5, 4, 30, 0, TimeSpan.FromHours(-6))));
        Assert.Equal("expiresAt", exception.ParamName);
        Assert.StartsWith("A password reset token time must be in UTC.", exception.Message);
    }

    [Fact]
    public void Constructor_ExpiresAtNotAfterCreatedAt_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PasswordResetToken(UserA, TokenHash, CreatedAt, CreatedAt));
        Assert.Equal("expiresAt", exception.ParamName);
        Assert.StartsWith("A password reset token must expire after it is created.", exception.Message);
    }

    [Fact]
    public void IsUsable_BeforeExpiry_ReturnsTrue()
    {
        PasswordResetToken token = CreateToken();
        Assert.True(token.IsUsable(new DateTimeOffset(2026, 12, 5, 10, 29, 59, TimeSpan.Zero)));
    }

    [Fact]
    public void IsUsable_AtExpiry_ReturnsFalse()
    {
        PasswordResetToken token = CreateToken();
        Assert.False(token.IsUsable(ExpiresAt));
    }

    [Fact]
    public void IsUsable_AfterUse_ReturnsFalse()
    {
        PasswordResetToken token = CreateToken();
        token.MarkUsed(new DateTimeOffset(2026, 12, 5, 10, 5, 0, TimeSpan.Zero));
        Assert.False(token.IsUsable(new DateTimeOffset(2026, 12, 5, 10, 6, 0, TimeSpan.Zero)));
    }

    [Fact]
    public void MarkUsed_Twice_KeepsTheFirstUseTime()
    {
        PasswordResetToken token = CreateToken();
        token.MarkUsed(new DateTimeOffset(2026, 12, 5, 10, 5, 0, TimeSpan.Zero));
        token.MarkUsed(new DateTimeOffset(2026, 12, 5, 10, 7, 0, TimeSpan.Zero));
        Assert.Equal(new DateTimeOffset(2026, 12, 5, 10, 5, 0, TimeSpan.Zero), token.UsedAt);
    }

    [Fact]
    public void MarkUsed_NotUtc_ThrowsArgumentException()
    {
        PasswordResetToken token = CreateToken();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => token.MarkUsed(new DateTimeOffset(2026, 12, 5, 4, 5, 0, TimeSpan.FromHours(-6))));
        Assert.Equal("now", exception.ParamName);
        Assert.StartsWith("A use time must be in UTC.", exception.Message);
        Assert.Null(token.UsedAt);
    }
}
