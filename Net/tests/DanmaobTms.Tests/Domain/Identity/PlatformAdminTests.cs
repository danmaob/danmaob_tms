using System;
using DanmaobTms.Domain.Common;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class PlatformAdminTests
{
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 8, 10, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
    private static PlatformAdmin CreateAdmin()
    {
        return new PlatformAdmin("root@example.com");
    }

    [Fact]
    public void Constructor_ValidEmail_NormalizesItAndIsActive()
    {
        PlatformAdmin admin = new PlatformAdmin("  Root@Example.COM ");
        Assert.NotEqual(Guid.Empty, admin.Id);
        Assert.Equal("root@example.com", admin.Email);
        Assert.True(admin.IsActive);
        Assert.Null(admin.PasswordHash);
        Assert.Equal(0, admin.FailedLoginCount);
        Assert.Null(admin.LockoutEndsAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankEmail_ThrowsArgumentException(string email)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformAdmin(email));
        Assert.Equal("email", exception.ParamName);
        Assert.StartsWith("A platform administrator requires an email.", exception.Message);
    }

    [Fact]
    public void Constructor_EmailWithoutAt_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformAdmin("root.example.com"));
        Assert.Equal("email", exception.ParamName);
        Assert.StartsWith("An email must contain '@'.", exception.Message);
    }

    [Fact]
    public void Deactivate_ActiveAdmin_BecomesInactive()
    {
        PlatformAdmin admin = CreateAdmin();
        admin.Deactivate();
        Assert.False(admin.IsActive);
    }

    [Fact]
    public void SetPasswordHash_Value_StoresItAndClearsLockout()
    {
        PlatformAdmin admin = CreateAdmin();
        admin.RegisterFailedLogin(Now, 1, LockoutDuration);
        admin.SetPasswordHash("hash-1");
        Assert.Equal("hash-1", admin.PasswordHash);
        Assert.Equal(0, admin.FailedLoginCount);
        Assert.Null(admin.LockoutEndsAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SetPasswordHash_Blank_ThrowsArgumentException(string passwordHash)
    {
        PlatformAdmin admin = CreateAdmin();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => admin.SetPasswordHash(passwordHash));
        Assert.Equal("passwordHash", exception.ParamName);
        Assert.StartsWith("A password hash cannot be empty.", exception.Message);
    }

    [Fact]
    public void PlatformAdmin_IsNotAudited()
    {
        Assert.False(typeof(IAudited).IsAssignableFrom(typeof(PlatformAdmin)));
    }

    [Fact]
    public void PlatformAdmin_IsNotTenantOwned()
    {
        Assert.False(typeof(ITenantOwned).IsAssignableFrom(typeof(PlatformAdmin)));
    }
}
