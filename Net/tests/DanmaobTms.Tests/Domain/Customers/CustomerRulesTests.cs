using DanmaobTms.Domain.Customers;
using Xunit;

namespace DanmaobTms.Tests.Domain.Customers;

public sealed class CustomerRulesTests
{
    [Theory]
    [InlineData("ABC010101AB1", true)]
    [InlineData("ABCD010101AB1", true)]
    [InlineData("A&C010101AB1", true)]
    [InlineData("ABC010101AB", false)]
    [InlineData("ABCD010101AB12", false)]
    [InlineData("ABC-10101AB1", false)]
    public void IsValidRfc_Value_ReturnsExpected(string rfc, bool expected)
    {
        bool result = CustomerRules.IsValidRfc(rfc);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("XEXX010101000", true)]
    [InlineData("XAXX010101000", true)]
    [InlineData("ABC010101AB1", false)]
    public void IsGenericRfc_Value_ReturnsExpected(string rfc, bool expected)
    {
        bool result = CustomerRules.IsGenericRfc(rfc);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("G03", true)]
    [InlineData("S01", true)]
    [InlineData("G0", false)]
    [InlineData("G-3", false)]
    public void IsValidCfdiUse_Value_ReturnsExpected(string? cfdiUse, bool expected)
    {
        bool result = CustomerRules.IsValidCfdiUse(cfdiUse);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("ABC010101AB1", null, null, true)]
    [InlineData("ABC010101AB1", "USA", null, false)]
    [InlineData("XEXX010101000", "USA", "123456789", true)]
    [InlineData("XEXX010101000", "MEX", "123456789", false)]
    [InlineData("XEXX010101000", "usa", "123456789", false)]
    [InlineData("XEXX010101000", "USA", null, false)]
    [InlineData("XEXX010101000", null, "123456789", false)]
    public void IsValidForeignData_Values_ReturnsExpected(string rfc, string? taxResidence, string? foreignTaxId, bool expected)
    {
        bool result = CustomerRules.IsValidForeignData(rfc, taxResidence, foreignTaxId);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(30, true)]
    [InlineData(365, true)]
    [InlineData(366, false)]
    public void IsValidCreditDays_Value_ReturnsExpected(int creditDays, bool expected)
    {
        bool result = CustomerRules.IsValidCreditDays(creditDays);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsValidFiscalData_ValidNationalCustomer_ReturnsTrue()
    {
        bool result = CustomerRules.IsValidFiscalData("ABC010101AB1", "Transportes del Bajio", "601", "37000", "G03", null, null);
        Assert.True(result);
    }

    [Fact]
    public void IsValidFiscalData_TaxRegimeWithLetters_ReturnsFalse()
    {
        bool result = CustomerRules.IsValidFiscalData("ABC010101AB1", "Transportes del Bajio", "60A", "37000", "G03", null, null);
        Assert.False(result);
    }

    [Theory]
    [InlineData("Planta Silao", "36100", "Av. Industrial", true)]
    [InlineData("", "36100", null, false)]
    [InlineData("Planta Silao", "3610", null, false)]
    [InlineData("Planta Silao", "36100", "", false)]
    public void IsValidAddress_Values_ReturnsExpected(string name, string postalCode, string? street, bool expected)
    {
        bool result = CustomerRules.IsValidAddress(name, postalCode, street, null, null, null, null, null);
        Assert.Equal(expected, result);
    }
}
