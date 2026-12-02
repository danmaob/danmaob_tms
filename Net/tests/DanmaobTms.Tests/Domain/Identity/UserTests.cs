using System;
using Xunit;
using DanmaobTms.Domain.Identity;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class UserTests
{
    private static readonly Guid AccountId = Guid.Parse("6b7c8d9e-0f1a-4b2c-9d3e-4f5a6b7c8d9e");

    [Fact]
    public void Constructor_ValidData_NormalizesEmailAndDisplayName()
    {
        User user = new User(AccountId, " Ana.Lopez@Ejemplo.MX ", "  Ana Lopez  ");

        Assert.Equal(AccountId, user.CustomerAccountId);
        Assert.Equal("ana.lopez@ejemplo.mx", user.Email);
        Assert.Equal("Ana Lopez", user.DisplayName);
        Assert.True(user.IsActive);
        Assert.NotEqual(Guid.Empty, user.Id);
    }

    [Fact]
    public void Constructor_EmptyCustomerAccount_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new User(Guid.Empty, "ana.lopez@ejemplo.mx", "Ana Lopez")
        );

        Assert.Equal("customerAccountId", exception.ParamName);
        Assert.StartsWith("A user requires a customer account.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankEmail_ThrowsArgumentException(string email)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new User(AccountId, email, "Ana Lopez")
        );

        Assert.Equal("email", exception.ParamName);
        Assert.StartsWith("A user requires an email.", exception.Message);
    }

    [Fact]
    public void Constructor_EmailWithoutAt_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new User(AccountId, "ana.lopez.ejemplo.mx", "Ana Lopez")
        );

        Assert.Equal("email", exception.ParamName);
        Assert.StartsWith("An email must contain '@'.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankDisplayName_ThrowsArgumentException(string displayName)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new User(AccountId, "ana.lopez@ejemplo.mx", displayName)
        );

        Assert.Equal("displayName", exception.ParamName);
        Assert.StartsWith("A user requires a display name.", exception.Message);
    }

    [Fact]
    public void Deactivate_ActiveUser_BecomesInactive()
    {
        User user = new User(AccountId, "ana.lopez@ejemplo.mx", "Ana Lopez");
        user.Deactivate();

        Assert.False(user.IsActive);
    }
}
