using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class UserSignInTests
{
    private static readonly Guid AccountA = Guid.Parse("7a8b9c0d-1e2f-4a3b-8c4d-5e6f7a8b9c0d");
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private static User CreateUser()
        => new User(AccountA, "ana@example.com", "Ana");

    [Fact]
    public void NewUser_HasNoPasswordAndNoLockout()
    {
        User user = CreateUser();

        Assert.Null(user.PasswordHash);

        Assert.Equal(0, user.FailedLoginCount);

        Assert.Null(user.LockoutEndsAt);

        Assert.False(user.IsLockedOut(Now));
    }

    [Fact]
    public void SetPasswordHash_Value_StoresItAndClearsLockout()
    {
        User user = CreateUser();
        user.RegisterFailedLogin(Now, 1, LockoutDuration);
        user.SetPasswordHash("hash-1");

        Assert.Equal("hash-1", user.PasswordHash);

        Assert.Null(user.LockoutEndsAt);

        Assert.Equal(0, user.FailedLoginCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SetPasswordHash_Blank_ThrowsArgumentException(string passwordHash)
    {
        User user = CreateUser();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => user.SetPasswordHash(passwordHash));

        Assert.Equal("passwordHash", exception.ParamName);

        Assert.StartsWith("A password hash cannot be empty.", exception.Message);
    }

    [Fact]
    public void RegisterFailedLogin_BelowMaximum_CountsWithoutLockout()
    {
        User user = CreateUser();

        for (int i = 0; i < 2; i++)
        {
            user.RegisterFailedLogin(Now, 5, LockoutDuration);
        }

        Assert.Equal(2, user.FailedLoginCount);

        Assert.Null(user.LockoutEndsAt);

        Assert.False(user.IsLockedOut(Now));
    }

    [Fact]
    public void RegisterFailedLogin_ReachesMaximum_LocksOutAndResetsCount()
    {
        User user = CreateUser();

        for (int attempt = 0; attempt < 5; attempt++)
        {
            user.RegisterFailedLogin(Now, 5, LockoutDuration);
        }

        Assert.Equal(Now.AddMinutes(15), user.LockoutEndsAt);

        Assert.Equal(0, user.FailedLoginCount);

        Assert.True(user.IsLockedOut(Now));

        Assert.False(user.IsLockedOut(Now.AddMinutes(15)));
    }

    [Fact]
    public void RegisterFailedLogin_MaximumBelowOne_ThrowsArgumentException()
    {
        User user = CreateUser();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => user.RegisterFailedLogin(Now, 0, LockoutDuration));

        Assert.Equal("maxFailedAttempts", exception.ParamName);

        Assert.StartsWith("The maximum of failed attempts must be at least 1.", exception.Message);
    }

    [Fact]
    public void RegisterFailedLogin_NonPositiveDuration_ThrowsArgumentException()
    {
        User user = CreateUser();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => user.RegisterFailedLogin(Now, 5, TimeSpan.Zero));

        Assert.Equal("lockoutDuration", exception.ParamName);

        Assert.StartsWith("A lockout duration must be positive.", exception.Message);
    }

    [Fact]
    public void RegisterFailedLogin_TimeNotUtc_ThrowsArgumentException()
    {
        User user = CreateUser();
        DateTimeOffset localTime = new DateTimeOffset(2026, 12, 4, 4, 0, 0, TimeSpan.FromHours(-6));

        ArgumentException exception = Assert.Throws<ArgumentException>(() => user.RegisterFailedLogin(localTime, 5, LockoutDuration));

        Assert.Equal("now", exception.ParamName);

        Assert.StartsWith("A login time must be in UTC.", exception.Message);
    }

    [Fact]
    public void RegisterSuccessfulLogin_AfterFailures_ResetsCountAndLockout()
    {
        User user = CreateUser();

        for (int i = 0; i < 2; i++)
        {
            user.RegisterFailedLogin(Now, 5, LockoutDuration);
        }

        user.RegisterSuccessfulLogin();

        Assert.Equal(0, user.FailedLoginCount);

        Assert.Null(user.LockoutEndsAt);
    }
}
