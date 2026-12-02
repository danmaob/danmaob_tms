using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class CustomerAccountTests
{
    [Fact]
    public void Constructor_ValidName_TrimsNameAndStartsActive()
    {
        string name = "  Transportes del Bajio  ";
        CustomerAccount account = new CustomerAccount(name);


        Assert.Equal("Transportes del Bajio", account.Name);
        Assert.True(account.IsActive);
        Assert.NotEqual(Guid.Empty, account.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankName_ThrowsArgumentException(string name)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new CustomerAccount(name));

        Assert.Equal("name", exception.ParamName);
        Assert.StartsWith("A customer account requires a name.", exception.Message);
    }

    [Fact]
    public void Deactivate_ActiveAccount_BecomesInactive()
    {
        CustomerAccount account = new CustomerAccount("Transportes del Bajio");

        account.Deactivate();

        Assert.False(account.IsActive);
    }
}
