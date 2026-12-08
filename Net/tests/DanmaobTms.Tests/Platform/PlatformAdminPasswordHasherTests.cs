using System;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Platform;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class PlatformAdminPasswordHasherTests
{
    private const string Password = "correct horse battery staple";

    private static PlatformAdmin CreateAdmin()
        => new PlatformAdmin("root@example.com");

    [Fact]
    public void HashPassword_Password_ReturnsAHashThatIsNotThePassword()
    {
        PlatformAdminPasswordHasher hasher = new PlatformAdminPasswordHasher();
        PlatformAdmin admin = CreateAdmin();
        string passwordHash = hasher.HashPassword(admin, Password);
        Assert.False(string.IsNullOrWhiteSpace(passwordHash));
        Assert.DoesNotContain(Password, passwordHash);
        Assert.True(passwordHash.Length <= 256);
    }

    [Fact]
    public void HashPassword_SamePasswordTwice_ReturnsDifferentHashes()
    {
        PlatformAdminPasswordHasher hasher = new PlatformAdminPasswordHasher();
        PlatformAdmin admin = CreateAdmin();
        string firstHash = hasher.HashPassword(admin, Password);
        string secondHash = hasher.HashPassword(admin, Password);
        Assert.NotEqual(firstHash, secondHash);
    }

    [Fact]
    public void VerifyPassword_SamePassword_ReturnsSucceeded()
    {
        PlatformAdminPasswordHasher hasher = new PlatformAdminPasswordHasher();
        PlatformAdmin admin = CreateAdmin();
        string passwordHash = hasher.HashPassword(admin, Password);
        PasswordCheck check = hasher.VerifyPassword(admin, passwordHash, Password);
        Assert.Equal(PasswordCheck.Succeeded, check);
    }

    [Fact]
    public void VerifyPassword_OtherPassword_ReturnsFailed()
    {
        PlatformAdminPasswordHasher hasher = new PlatformAdminPasswordHasher();
        PlatformAdmin admin = CreateAdmin();
        string passwordHash = hasher.HashPassword(admin, Password);
        PasswordCheck check = hasher.VerifyPassword(admin, passwordHash, "wrong horse battery staple");
        Assert.Equal(PasswordCheck.Failed, check);
    }

    [Fact]
    public void HashPassword_EmptyPassword_ThrowsArgumentException()
    {
        PlatformAdminPasswordHasher hasher = new PlatformAdminPasswordHasher();
        PlatformAdmin admin = CreateAdmin();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => hasher.HashPassword(admin, string.Empty));
        Assert.Equal("password", exception.ParamName);
        Assert.StartsWith("A password cannot be empty.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void VerifyPassword_BlankHash_ThrowsArgumentException(string passwordHash)
    {
        PlatformAdminPasswordHasher hasher = new PlatformAdminPasswordHasher();
        PlatformAdmin admin = CreateAdmin();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => hasher.VerifyPassword(admin, passwordHash, Password));
        Assert.Equal("passwordHash", exception.ParamName);
        Assert.StartsWith("A password hash cannot be empty.", exception.Message);
    }

    [Fact]
    public void VerifyPassword_EmptyPassword_ThrowsArgumentException()
    {
        PlatformAdminPasswordHasher hasher = new PlatformAdminPasswordHasher();
        PlatformAdmin admin = CreateAdmin();
        string passwordHash = hasher.HashPassword(admin, Password);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => hasher.VerifyPassword(admin, passwordHash, string.Empty));
        Assert.Equal("password", exception.ParamName);
        Assert.StartsWith("A password cannot be empty.", exception.Message);
    }
}
