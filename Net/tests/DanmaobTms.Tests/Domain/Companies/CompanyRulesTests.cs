using DanmaobTms.Domain.Companies;
using Xunit;

namespace DanmaobTms.Tests.Domain.Companies;

public sealed class CompanyRulesTests
{
    [Fact]
    public void IsValidLegalName_OneToThreeHundredCharacters_ReturnsTrue()
    {
        Assert.True(CompanyRules.IsValidLegalName("A"));
        Assert.True(CompanyRules.IsValidLegalName(new string('A', CompanyRules.LegalNameMaxLength)));
    }

    [Fact]
    public void IsValidLegalName_EmptyOrLongerThanTheMaximum_ReturnsFalse()
    {
        Assert.False(CompanyRules.IsValidLegalName(""));
        Assert.False(CompanyRules.IsValidLegalName(new string('A', CompanyRules.LegalNameMaxLength + 1)));
    }

    [Theory]
    [InlineData("601")]
    [InlineData("626")]
    public void IsValidTaxRegime_ThreeDigits_ReturnsTrue(string taxRegime)
    {
        Assert.True(CompanyRules.IsValidTaxRegime(taxRegime));
    }

    [Theory]
    [InlineData("")]
    [InlineData("60")]
    [InlineData("6011")]
    [InlineData("60a")]
    public void IsValidTaxRegime_NotThreeDigits_ReturnsFalse(string taxRegime)
    {
        Assert.False(CompanyRules.IsValidTaxRegime(taxRegime));
    }

    [Theory]
    [InlineData("36500")]
    [InlineData("01000")]
    public void IsValidPostalCode_FiveDigits_ReturnsTrue(string postalCode)
    {
        Assert.True(CompanyRules.IsValidPostalCode(postalCode));
    }

    [Theory]
    [InlineData("")]
    [InlineData("3650")]
    [InlineData("365000")]
    [InlineData("3650a")]
    public void IsValidPostalCode_NotFiveDigits_ReturnsFalse(string postalCode)
    {
        Assert.False(CompanyRules.IsValidPostalCode(postalCode));
    }
}
