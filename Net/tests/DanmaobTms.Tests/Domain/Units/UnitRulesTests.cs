using DanmaobTms.Domain.Units;
using DanmaobTms.Tests.Units;
using Xunit;

namespace DanmaobTms.Tests.Domain.Units;

public sealed class UnitRulesTests
{
    [Theory]
    [InlineData("ECO-01", 1, 20, true)]
    [InlineData("", 1, 20, false)]
    [InlineData(" ECO-01", 1, 20, false)]
    [InlineData("ECO|01", 1, 20, false)]
    [InlineData("AB", 3, 50, false)]
    public void IsValidText_Value_ReturnsExpected(string value, int minLength, int maxLength, bool expected)
    {
        bool result = UnitRules.IsValidText(value, minLength, maxLength);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("Kenworth", true)]
    [InlineData("", false)]
    public void IsValidDescription_Value_ReturnsExpected(string? description, bool expected)
    {
        bool result = UnitRules.IsValidDescription(description);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("TPAF01", true)]
    [InlineData("OTROEVGP", true)]
    [InlineData("tpaf01", false)]
    [InlineData("TP-01", false)]
    [InlineData("", false)]
    public void IsValidCatalogKey_Value_ReturnsExpected(string key, bool expected)
    {
        bool result = UnitRules.IsValidCatalogKey(key);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsValidCatalogKey_FiftyCharacters_ReturnsTrue()
    {
        string key = new string('C', 50);
        bool result = UnitRules.IsValidCatalogKey(key);
        Assert.True(result);
    }

    [Fact]
    public void IsValidCatalogKey_FiftyOneCharacters_ReturnsFalse()
    {
        string key = new string('C', 51);
        bool result = UnitRules.IsValidCatalogKey(key);
        Assert.False(result);
    }

    [Theory]
    [InlineData("501AA", true)]
    [InlineData("ABC1234", true)]
    [InlineData("AB12", false)]
    [InlineData("ABC12345", false)]
    [InlineData("ABC-12", false)]
    [InlineData("abc123", false)]
    public void IsValidPlate_Value_ReturnsExpected(string plate, bool expected)
    {
        bool result = UnitRules.IsValidPlate(plate);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1900, true)]
    [InlineData(2099, true)]
    [InlineData(1899, false)]
    [InlineData(2100, false)]
    public void IsValidModelYear_Value_ReturnsExpected(int modelYear, bool expected)
    {
        bool result = UnitRules.IsValidModelYear(modelYear);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("0.01", true)]
    [InlineData("999.99", true)]
    [InlineData("0", false)]
    [InlineData("1000", false)]
    [InlineData("12.345", false)]
    public void IsValidWeight_Value_ReturnsExpected(string weightText, bool expected)
    {
        decimal weightTons = decimal.Parse(weightText, System.Globalization.CultureInfo.InvariantCulture);
        bool result = UnitRules.IsValidWeight(weightTons);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData("GNP Seguros", "MA-7788", true)]
    [InlineData("GNP Seguros", null, false)]
    [InlineData(null, "MA-7788", false)]
    [InlineData("GN", "MA-7788", false)]
    public void IsValidEnvironmentalInsurance_Values_ReturnsExpected(string? insurer, string? policy, bool expected)
    {
        bool result = UnitRules.IsValidEnvironmentalInsurance(insurer, policy);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsValidLessor_OwnedWithoutLessor_ReturnsTrue()
    {
        bool result = UnitRules.IsValidLessor(UnitOwnership.Owned, null);
        Assert.True(result);
    }

    [Fact]
    public void IsValidLessor_OwnedWithLessor_ReturnsFalse()
    {
        UnitLessor lessor = new UnitLessor("Arrendadora del Bajio", "ABA010101AB1", null, null, "PT03");
        bool result = UnitRules.IsValidLessor(UnitOwnership.Owned, lessor);
        Assert.False(result);
    }

    [Fact]
    public void IsValidLessor_LeasedWithoutLessor_ReturnsFalse()
    {
        bool result = UnitRules.IsValidLessor(UnitOwnership.Leased, null);
        Assert.False(result);
    }

    [Fact]
    public void IsValidLessor_LeasedWithRfc_ReturnsTrue()
    {
        UnitLessor lessor = new UnitLessor("Arrendadora del Bajio", "ABA010101AB1", null, null, "PT03");
        bool result = UnitRules.IsValidLessor(UnitOwnership.Leased, lessor);
        Assert.True(result);
    }

    [Fact]
    public void IsValidLessor_LeasedForeign_ReturnsTrue()
    {
        UnitLessor lessor = new UnitLessor("Texas Leasing", null, "123456789", "USA", "PT03");
        bool result = UnitRules.IsValidLessor(UnitOwnership.Leased, lessor);
        Assert.True(result);
    }

    [Fact]
    public void IsValidLessor_ForeignResidingInMexico_ReturnsFalse()
    {
        UnitLessor lessor = new UnitLessor("Texas Leasing", null, "123456789", "MEX", "PT03");
        bool result = UnitRules.IsValidLessor(UnitOwnership.Leased, lessor);
        Assert.False(result);
    }

    [Fact]
    public void IsValidLessor_RfcAndForeignTaxId_ReturnsFalse()
    {
        UnitLessor lessor = new UnitLessor("Arrendadora del Bajio", "ABA010101AB1", "123456789", null, "PT03");
        bool result = UnitRules.IsValidLessor(UnitOwnership.Leased, lessor);
        Assert.False(result);
    }

    [Fact]
    public void IsValidLessor_InvalidTransportPart_ReturnsFalse()
    {
        UnitLessor lessor = new UnitLessor("Arrendadora del Bajio", "ABA010101AB1", null, null, "pt-03");
        bool result = UnitRules.IsValidLessor(UnitOwnership.Leased, lessor);
        Assert.False(result);
    }

    [Fact]
    public void IsValidLessor_UndefinedOwnership_ReturnsFalse()
    {
        bool result = UnitRules.IsValidLessor((UnitOwnership)0, null);
        Assert.False(result);
    }

    [Fact]
    public void FindInvalidField_ValidOwnedUnit_ReturnsNull()
    {
        UnitField? field = UnitRules.FindInvalidField(UnitDatabase.CreateDetails("ECO-01"));
        Assert.Null(field);
    }

    [Fact]
    public void FindInvalidField_ValidLeasedUnit_ReturnsNull()
    {
        UnitField? field = UnitRules.FindInvalidField(UnitDatabase.CreateLeasedDetails("ECO-02"));
        Assert.Null(field);
    }

    [Fact]
    public void FindInvalidField_EmptyEconomicNumber_ReturnsEconomicNumber()
    {
        UnitField? field = UnitRules.FindInvalidField(UnitDatabase.CreateDetails(""));
        Assert.Equal(UnitField.EconomicNumber, field);
    }

    [Fact]
    public void FindInvalidField_ShortLiabilityPolicy_ReturnsLiabilityInsurance()
    {
        UnitDetails details = UnitDatabase.CreateDetails("ECO-01") with { LiabilityPolicy = "RC" };
        UnitField? field = UnitRules.FindInvalidField(details);
        Assert.Equal(UnitField.LiabilityInsurance, field);
    }

    [Fact]
    public void FindInvalidField_LeasedWithoutLessor_ReturnsLessor()
    {
        UnitDetails details = UnitDatabase.CreateDetails("ECO-01") with { Ownership = UnitOwnership.Leased };
        UnitField? field = UnitRules.FindInvalidField(details);
        Assert.Equal(UnitField.Lessor, field);
    }
}
