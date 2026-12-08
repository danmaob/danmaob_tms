using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class PlatformAdminSignInTests
{
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 8, 10, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private static PlatformAdmin CreateAdmin()
    {
        return new PlatformAdmin("root@example.com");
    }

    [Fact]
    public void IsLockedOut_WithoutLockout_ReturnsFalse()
    {
        PlatformAdmin admin = CreateAdmin();
        Assert.False(admin.IsLockedOut(Now));
    }

    [Fact]
    public void RegisterFailedLogin_BelowMaximum_CountsWithoutLockout()
    {
        PlatformAdmin admin = CreateAdmin();
        admin.RegisterFailedLogin(Now, 5, LockoutDuration);
        admin.RegisterFailedLogin(Now, 5, LockoutDuration);
        Assert.Equal(2, admin.FailedLoginCount);
        Assert.Null(admin.LockoutEndsAt);
        Assert.False(admin.IsLockedOut(Now));
    }

    [Fact]
    public void RegisterFailedLogin_ReachesMaximum_LocksOutAndResetsCount()
    {
        PlatformAdmin admin = CreateAdmin();
        admin.RegisterFailedLogin(Now, 3, LockoutDuration);
        admin.RegisterFailedLogin(Now, 3, LockoutDuration);
        admin.RegisterFailedLogin(Now, 3, LockoutDuration);
        Assert.Equal(Now.AddMinutes(15), admin.LockoutEndsAt);
        Assert.Equal(0, admin.FailedLoginCount);
        Assert.True(admin.IsLockedOut(Now.AddMinutes(14)));
    }

    [Fact]
    public void IsLockedOut_AtTheLockoutEnd_ReturnsFalse()
    {
        PlatformAdmin admin = CreateAdmin();
        admin.RegisterFailedLogin(Now, 1, LockoutDuration);
        Assert.False(admin.IsLockedOut(Now.AddMinutes(15)));
    }

    [Fact]
    public void RegisterFailedLogin_MaximumBelowOne_ThrowsArgumentException()
    {
        PlatformAdmin admin = CreateAdmin();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => admin.RegisterFailedLogin(Now, 0, LockoutDuration));
        Assert.Equal("maxFailedAttempts", exception.ParamName);
        Assert.StartsWith("The maximum of failed attempts must be at least 1.", exception.Message);
    }

    [Fact]
    public void RegisterFailedLogin_NonPositiveDuration_ThrowsArgumentException()
    {
        PlatformAdmin admin = CreateAdmin();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => admin.RegisterFailedLogin(Now, 5, TimeSpan.Zero));
        Assert.Equal("lockoutDuration", exception.ParamName);
        Assert.StartsWith("A lockout duration must be positive.", exception.Message);
    }

    [Fact]
    public void RegisterFailedLogin_TimeNotUtc_ThrowsArgumentException()
    {
        PlatformAdmin admin = CreateAdmin();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => admin.RegisterFailedLogin(new DateTimeOffset(2026, 12, 8, 4, 0, 0, TimeSpan.FromHours(-6)), 5, LockoutDuration));
        Assert.Equal("now", exception.ParamName);
        Assert.StartsWith("A login time must be in UTC.", exception.Message);
    }

    [Fact]
    public void RegisterSuccessfulLogin_AfterFailures_ResetsCountAndLockout()
    {
        PlatformAdmin admin = CreateAdmin();
        admin.RegisterFailedLogin(Now, 1, LockoutDuration);
        admin.RegisterFailedLogin(Now, 5, LockoutDuration);
        admin.RegisterSuccessfulLogin();
        Assert.Equal(0, admin.FailedLoginCount);
        Assert.Null(admin.LockoutEndsAt);
    }
}
