using System;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class UserPasswordHasherTests
{
    private const string Password = "correct horse battery staple";
    private static readonly Guid AccountA = Guid.Parse("4b5c6d7e-8f9a-4b0c-9d1e-3f4a5b6c7d8e");
    private static User CreateUser()
    {
        return new User(AccountA, "ana@example.com", "Ana");
    }

    [Fact]
    public void HashPassword_Password_ReturnsAHashThatIsNotThePassword()
    {
        UserPasswordHasher hasher = new UserPasswordHasher();
        User user = CreateUser();
        string passwordHash = hasher.HashPassword(user, Password);
        Assert.False(string.IsNullOrWhiteSpace(passwordHash));
        Assert.NotEqual(Password, passwordHash);
        Assert.DoesNotContain(Password, passwordHash);
    }

    [Fact]
    public void HashPassword_SamePasswordTwice_ReturnsDifferentHashes()
    {
        UserPasswordHasher hasher = new UserPasswordHasher();
        User user = CreateUser();
        string firstHash = hasher.HashPassword(user, Password);
        string secondHash = hasher.HashPassword(user, Password);
        Assert.NotEqual(firstHash, secondHash);
    }

    [Fact]
    public void HashPassword_FitsInThePasswordHashColumn()
    {
        UserPasswordHasher hasher = new UserPasswordHasher();
        User user = CreateUser();
        string passwordHash = hasher.HashPassword(user, Password);
        Assert.True(passwordHash.Length <= 256);
    }

    [Fact]
    public void VerifyPassword_SamePassword_ReturnsSucceeded()
    {
        UserPasswordHasher hasher = new UserPasswordHasher();
        User user = CreateUser();
        string passwordHash = hasher.HashPassword(user, Password);
        PasswordCheck check = hasher.VerifyPassword(user, passwordHash, Password);
        Assert.Equal(PasswordCheck.Succeeded, check);
    }

    [Fact]
    public void VerifyPassword_OtherPassword_ReturnsFailed()
    {
        UserPasswordHasher hasher = new UserPasswordHasher();
        User user = CreateUser();
        string passwordHash = hasher.HashPassword(user, Password);
        PasswordCheck check = hasher.VerifyPassword(user, passwordHash, "wrong horse battery staple");
        Assert.Equal(PasswordCheck.Failed, check);
    }

    [Fact]
    public void PasswordCheck_HasTheThreeResults()
    {
        PasswordCheck[] values = Enum.GetValues<PasswordCheck>();
        Assert.Equal(3, values.Length);
        Assert.Equal(0, (int)PasswordCheck.Failed);
        Assert.Equal(1, (int)PasswordCheck.Succeeded);
        Assert.Equal(2, (int)PasswordCheck.SucceededRehashNeeded);
    }

    [Fact]
    public void HashPassword_EmptyPassword_ThrowsArgumentException()
    {
        UserPasswordHasher hasher = new UserPasswordHasher();
        User user = CreateUser();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => hasher.HashPassword(user, string.Empty));
        Assert.Equal("password", exception.ParamName);
        Assert.StartsWith("A password cannot be empty.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void VerifyPassword_BlankHash_ThrowsArgumentException(string passwordHash)
    {
        UserPasswordHasher hasher = new UserPasswordHasher();
        User user = CreateUser();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => hasher.VerifyPassword(user, passwordHash, Password));
        Assert.Equal("passwordHash", exception.ParamName);
        Assert.StartsWith("A password hash cannot be empty.", exception.Message);
    }

    [Fact]
    public void VerifyPassword_EmptyPassword_ThrowsArgumentException()
    {
        UserPasswordHasher hasher = new UserPasswordHasher();
        User user = CreateUser();
        string passwordHash = hasher.HashPassword(user, Password);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => hasher.VerifyPassword(user, passwordHash, string.Empty));
        Assert.Equal("password", exception.ParamName);
        Assert.StartsWith("A password cannot be empty.", exception.Message);
    }
}
