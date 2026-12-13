using DanmaobTms.Application.Platform;
using DanmaobTms.Infrastructure.Platform;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class CompanyOnboardingRulesTests
{
    [Fact]
    public void Normalize_DataWithSpaces_TrimsAndFixesTheCase()
    {
        CompanyOnboardingInput input = new CompanyOnboardingInput(" tle010101ab1 ", " Transportes Leon SA de CV ", " 37000 ", " osl ", " vl ", " fl ", " Ana@Example.com ", " Ana Leon ");
        CompanyOnboardingInput normalized = CompanyOnboardingRules.Normalize(input);
        Assert.Equal("TLE010101AB1", normalized.Rfc);
        Assert.Equal("Transportes Leon SA de CV", normalized.LegalName);
        Assert.Equal("37000", normalized.PostalCode);
        Assert.Equal("OSL", normalized.ServiceOrderSeries);
        Assert.Equal("VL", normalized.TripSeries);
        Assert.Equal("FL", normalized.InvoiceSeries);
        Assert.Equal("ana@example.com", normalized.AdministratorEmail);
        Assert.Equal("Ana Leon", normalized.AdministratorName);
    }

    [Fact]
    public void Validate_ValidData_ReturnsNull()
    {
        CompanyOnboardingInput input = new CompanyOnboardingInput("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "ana@example.com", "Ana Leon");
        Assert.Null(CompanyOnboardingRules.Validate(input));
    }

    [Theory]
    [InlineData("TLE0101AB1")]
    [InlineData("TLE010101AB12X")]
    [InlineData("TLE-10101AB1")]
    public void Validate_InvalidRfc_ReturnsInvalidRfc(string rfc)
    {
        CompanyOnboardingInput input = new CompanyOnboardingInput(rfc, "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "ana@example.com", "Ana Leon");
        Assert.Equal(CompanyOnboardingStatus.InvalidRfc, CompanyOnboardingRules.Validate(input));
    }

    [Fact]
    public void Validate_EmptyLegalName_ReturnsInvalidLegalName()
    {
        CompanyOnboardingInput input = new CompanyOnboardingInput("TLE010101AB1", "", "37000", "OSL", "VL", "FL", "ana@example.com", "Ana Leon");
        Assert.Equal(CompanyOnboardingStatus.InvalidLegalName, CompanyOnboardingRules.Validate(input));
    }

    [Fact]
    public void Validate_ShortPostalCode_ReturnsInvalidPostalCode()
    {
        CompanyOnboardingInput input = new CompanyOnboardingInput("TLE010101AB1", "Transportes Leon SA de CV", "3700", "OSL", "VL", "FL", "ana@example.com", "Ana Leon");
        Assert.Equal(CompanyOnboardingStatus.InvalidPostalCode, CompanyOnboardingRules.Validate(input));
    }

    [Theory]
    [InlineData("OS-L", "VL", "FL")]
    [InlineData("OSL", "", "FL")]
    [InlineData("OSL", "VL", "FL345678901")]
    public void Validate_InvalidSeries_ReturnsInvalidSeries(string serviceOrderSeries, string tripSeries, string invoiceSeries)
    {
        CompanyOnboardingInput input = new CompanyOnboardingInput("TLE010101AB1", "Transportes Leon SA de CV", "37000", serviceOrderSeries, tripSeries, invoiceSeries, "ana@example.com", "Ana Leon");
        Assert.Equal(CompanyOnboardingStatus.InvalidSeries, CompanyOnboardingRules.Validate(input));
    }

    [Theory]
    [InlineData("ana.example.com")]
    [InlineData("@example.com")]
    [InlineData("ana@")]
    [InlineData("ana@leon@example.com")]
    [InlineData("ana leon@example.com")]
    public void Validate_InvalidEmail_ReturnsInvalidEmail(string email)
    {
        CompanyOnboardingInput input = new CompanyOnboardingInput("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", email, "Ana Leon");
        Assert.Equal(CompanyOnboardingStatus.InvalidEmail, CompanyOnboardingRules.Validate(input));
    }

    [Fact]
    public void Validate_EmptyAdministratorName_ReturnsInvalidAdministratorName()
    {
        CompanyOnboardingInput input = new CompanyOnboardingInput("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "ana@example.com", "");
        Assert.Equal(CompanyOnboardingStatus.InvalidAdministratorName, CompanyOnboardingRules.Validate(input));
    }

    [Fact]
    public void IsValidRfc_RfcWithAmpersandAndEnie_ReturnsTrue()
    {
        Assert.True(CompanyOnboardingRules.IsValidRfc("\u00d1&A010101AB1"));
    }
}
