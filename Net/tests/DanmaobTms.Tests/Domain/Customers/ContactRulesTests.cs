using DanmaobTms.Domain.Customers;
using Xunit;

namespace DanmaobTms.Tests.Domain.Customers;

public sealed class ContactRulesTests
{
    [Theory]
    [InlineData("", false)]
    [InlineData("Maria Lopez", true)]
    public void IsValidName_Value_ReturnsExpected(string name, bool expected)
    {
        bool result = ContactRules.IsValidName(name);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("cobranza@cliente.mx", true)]
    [InlineData("@cliente.mx", false)]
    [InlineData("cobranza@", false)]
    [InlineData("cobranza@cliente@mx", false)]
    [InlineData("cobranza @cliente.mx", false)]
    public void IsValidEmail_Value_ReturnsExpected(string? email, bool expected)
    {
        bool result = ContactRules.IsValidEmail(email);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("+52 (462) 123-4567", true)]
    [InlineData("462.123.4567", false)]
    [InlineData("", false)]
    public void IsValidPhone_Value_ReturnsExpected(string? phone, bool expected)
    {
        bool result = ContactRules.IsValidPhone(phone);
        Assert.Equal(expected, result);
    }
}
