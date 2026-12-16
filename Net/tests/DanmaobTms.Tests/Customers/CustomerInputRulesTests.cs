using DanmaobTms.Application.Customers;
using DanmaobTms.Infrastructure.Customers;
using Xunit;

namespace DanmaobTms.Tests.Customers;

public sealed class CustomerInputRulesTests
{
    [Fact]
    public void Normalize_NationalCustomer_TrimsAndUppercasesTheCodes()
    {
        CustomerInput input = new CustomerInput(" abc010101ab1 ", " Transportes del Bajio ", " 601 ", " 37000 ", " g03 ", "  ", " ", 15);
        CustomerInput normalized = CustomerInputRules.Normalize(input);
        Assert.Equal("ABC010101AB1", normalized.Rfc);
        Assert.Equal("Transportes del Bajio", normalized.LegalName);
        Assert.Equal("601", normalized.TaxRegime);
        Assert.Equal("37000", normalized.FiscalPostalCode);
        Assert.Equal("G03", normalized.CfdiUse);
        Assert.Null(normalized.TaxResidence);
        Assert.Null(normalized.ForeignTaxId);
        Assert.Equal(15, normalized.CreditDays);
    }

    [Fact]
    public void Normalize_ForeignCustomer_UppercasesTheCountry()
    {
        CustomerInput input = new CustomerInput("xexx010101000", "Freight Lines Inc", "616", "37000", null, " usa ", " 123456789 ", null);
        CustomerInput normalized = CustomerInputRules.Normalize(input);
        Assert.Equal("XEXX010101000", normalized.Rfc);
        Assert.Null(normalized.CfdiUse);
        Assert.Equal("USA", normalized.TaxResidence);
        Assert.Equal("123456789", normalized.ForeignTaxId);
        Assert.Null(normalized.CreditDays);
    }

    [Fact]
    public void Validate_ValidInputWithoutCreditDays_ReturnsNull()
    {
        CustomerInput input = new CustomerInput("ABC010101AB1", "Transportes del Bajio", "601", "37000", "G03", null, null, null);
        CustomerCommandStatus? status = CustomerInputRules.Validate(input);
        Assert.Null(status);
    }

    [Theory]
    [InlineData("ABC01", "Transportes del Bajio", "601", "37000", "G03", 30, CustomerCommandStatus.InvalidRfc)]
    [InlineData("ABC010101AB1", "", "601", "37000", "G03", 30, CustomerCommandStatus.InvalidLegalName)]
    [InlineData("ABC010101AB1", "Transportes del Bajio", "6010", "37000", "G03", 30, CustomerCommandStatus.InvalidTaxRegime)]
    [InlineData("ABC010101AB1", "Transportes del Bajio", "601", "3700", "G03", 30, CustomerCommandStatus.InvalidPostalCode)]
    [InlineData("ABC010101AB1", "Transportes del Bajio", "601", "37000", "G3", 30, CustomerCommandStatus.InvalidCfdiUse)]
    [InlineData("ABC010101AB1", "Transportes del Bajio", "601", "37000", "G03", 366, CustomerCommandStatus.InvalidCreditDays)]
    public void Validate_InvalidValue_ReturnsItsStatus(string rfc, string legalName, string taxRegime, string fiscalPostalCode, string? cfdiUse, int creditDays, CustomerCommandStatus expected)
    {
        CustomerInput input = new CustomerInput(rfc, legalName, taxRegime, fiscalPostalCode, cfdiUse, null, null, creditDays);
        CustomerCommandStatus? status = CustomerInputRules.Validate(input);
        Assert.Equal(expected, status);
    }

    [Fact]
    public void Validate_ForeignRfcWithoutTaxId_ReturnsInvalidForeignData()
    {
        CustomerInput input = new CustomerInput("XEXX010101000", "Freight Lines Inc", "616", "37000", "S01", "USA", null, null);
        CustomerCommandStatus? status = CustomerInputRules.Validate(input);
        Assert.Equal(CustomerCommandStatus.InvalidForeignData, status);
    }

    [Fact]
    public void Validate_NationalRfcWithCountry_ReturnsInvalidForeignData()
    {
        CustomerInput input = new CustomerInput("ABC010101AB1", "Transportes del Bajio", "601", "37000", "G03", "USA", null, null);
        CustomerCommandStatus? status = CustomerInputRules.Validate(input);
        Assert.Equal(CustomerCommandStatus.InvalidForeignData, status);
    }
}
