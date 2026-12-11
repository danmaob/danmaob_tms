using DanmaobTms.Domain.Branches;
using Xunit;

namespace DanmaobTms.Tests.Domain.Branches;

public sealed class BranchRulesTests
{
    [Fact]
    public void MainBranchName_IsMatriz()
    {
        Assert.Equal("Matriz", BranchRules.MainBranchName);
    }

    [Fact]
    public void IsValidName_OneToOneHundredCharacters_ReturnsTrue()
    {
        Assert.True(BranchRules.IsValidName("M"));
        Assert.True(BranchRules.IsValidName(new string('A', BranchRules.NameMaxLength)));
    }

    [Fact]
    public void IsValidName_EmptyOrLongerThanTheMaximum_ReturnsFalse()
    {
        Assert.False(BranchRules.IsValidName(""));
        Assert.False(BranchRules.IsValidName(new string('A', BranchRules.NameMaxLength + 1)));
    }

    [Fact]
    public void IsValidAddressPart_NullOrWithinTheMaximum_ReturnsTrue()
    {
        Assert.True(BranchRules.IsValidAddressPart(null, BranchRules.NumberMaxLength));
        Assert.True(BranchRules.IsValidAddressPart("1200", BranchRules.NumberMaxLength));
        Assert.True(BranchRules.IsValidAddressPart(new string('A', BranchRules.AddressMaxLength), BranchRules.AddressMaxLength));
    }

    [Fact]
    public void IsValidAddressPart_EmptyOrLongerThanTheMaximum_ReturnsFalse()
    {
        Assert.False(BranchRules.IsValidAddressPart("", BranchRules.NumberMaxLength));
        Assert.False(BranchRules.IsValidAddressPart(new string('9', BranchRules.NumberMaxLength + 1), BranchRules.NumberMaxLength));
    }

    [Theory]
    [InlineData("A")]
    [InlineData("OS")]
    [InlineData("v2026")]
    [InlineData("ABCDEFGHIJ")]
    public void IsValidSeries_OneToTenLettersOrDigits_ReturnsTrue(string series)
    {
        Assert.True(BranchRules.IsValidSeries(series));
    }

    [Theory]
    [InlineData("")]
    [InlineData("ABCDEFGHIJK")]
    [InlineData("O-S")]
    [InlineData("O S")]
    public void IsValidSeries_InvalidSeries_ReturnsFalse(string series)
    {
        Assert.False(BranchRules.IsValidSeries(series));
    }
}
