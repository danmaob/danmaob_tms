using System;
using DanmaobTms.Application.Units;
using DanmaobTms.Domain.Documents;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Units;
using Xunit;

namespace DanmaobTms.Tests.Units;

public sealed class UnitInputRulesTests
{
    [Fact]
    public void Normalize_Unit_CleansTheTexts()
    {
        UnitDetails details = new UnitDetails(" ECO-01 ", " ", " T680 ", " tpaf01 ", " 0X2XTXZ0X5X0X3X2X1X0 ", " t3s2 ", 9.5m, "501-aa 1", 2022, " Seguros Atlas ", " RC-123456 ", " ", null, UnitOwnership.Owned, null);
        UnitDetails normalized = UnitInputRules.Normalize(details);
        Assert.Equal("ECO-01", normalized.EconomicNumber);
        Assert.Null(normalized.Brand);
        Assert.Equal("T680", normalized.Model);
        Assert.Equal("TPAF01", normalized.PermitType);
        Assert.Equal("0X2XTXZ0X5X0X3X2X1X0", normalized.PermitNumber);
        Assert.Equal("T3S2", normalized.VehicleConfiguration);
        Assert.Equal("501AA1", normalized.Plate);
        Assert.Equal("Seguros Atlas", normalized.LiabilityInsurer);
        Assert.Equal("RC-123456", normalized.LiabilityPolicy);
        Assert.Null(normalized.EnvironmentalInsurer);
        Assert.Null(normalized.Lessor);
    }

    [Fact]
    public void NormalizeLessor_Lessor_CleansTheTexts()
    {
        UnitLessor lessor = new UnitLessor(" Texas Leasing ", " ", " 123456789 ", " usa ", " pt03 ");
        UnitLessor? normalized = UnitInputRules.NormalizeLessor(lessor);
        Assert.NotNull(normalized);
        Assert.Equal("Texas Leasing", normalized.Name);
        Assert.Null(normalized.Rfc);
        Assert.Equal("123456789", normalized.ForeignTaxId);
        Assert.Equal("USA", normalized.TaxResidence);
        Assert.Equal("PT03", normalized.TransportPart);
    }

    [Theory]
    [InlineData(UnitField.EconomicNumber, UnitCommandStatus.InvalidEconomicNumber)]
    [InlineData(UnitField.Description, UnitCommandStatus.InvalidDescription)]
    [InlineData(UnitField.PermitType, UnitCommandStatus.InvalidPermitType)]
    [InlineData(UnitField.PermitNumber, UnitCommandStatus.InvalidPermitNumber)]
    [InlineData(UnitField.VehicleConfiguration, UnitCommandStatus.InvalidVehicleConfiguration)]
    [InlineData(UnitField.Weight, UnitCommandStatus.InvalidWeight)]
    [InlineData(UnitField.Plate, UnitCommandStatus.InvalidPlate)]
    [InlineData(UnitField.ModelYear, UnitCommandStatus.InvalidModelYear)]
    [InlineData(UnitField.LiabilityInsurance, UnitCommandStatus.InvalidLiabilityInsurance)]
    [InlineData(UnitField.EnvironmentalInsurance, UnitCommandStatus.InvalidEnvironmentalInsurance)]
    [InlineData(UnitField.Lessor, UnitCommandStatus.InvalidLessor)]
    public void ToStatus_Field_ReturnsItsStatus(UnitField field, UnitCommandStatus expected)
    {
        UnitCommandStatus status = UnitInputRules.ToStatus(field);
        Assert.Equal(expected, status);
    }

    [Fact]
    public void Validate_ValidUnit_ReturnsNull()
    {
        UnitCommandStatus? status = UnitInputRules.Validate(UnitDatabase.CreateDetails("ECO-01"));
        Assert.Null(status);
    }

    [Fact]
    public void Validate_InvalidModelYear_ReturnsInvalidModelYear()
    {
        UnitDetails details = UnitDatabase.CreateDetails("ECO-01") with { ModelYear = 1899 };
        UnitCommandStatus? status = UnitInputRules.Validate(details);
        Assert.Equal(UnitCommandStatus.InvalidModelYear, status);
    }

    [Fact]
    public void NormalizeDocument_Document_CleansTheTexts()
    {
        DocumentInput input = new DocumentInput(ExpiringDocumentType.SctPermit, " PER-1 ", " ", null, new DateOnly(2027, 6, 30));
        DocumentInput normalized = UnitInputRules.NormalizeDocument(input);
        Assert.Equal("PER-1", normalized.Number);
        Assert.Null(normalized.Issuer);
    }

    [Fact]
    public void ValidateDocument_ValidDocument_ReturnsNull()
    {
        DocumentInput input = new DocumentInput(ExpiringDocumentType.CirculationCard, "TC-1", "SICT", new DateOnly(2026, 1, 1), new DateOnly(2027, 6, 30));
        UnitCommandStatus? status = UnitInputRules.ValidateDocument(input);
        Assert.Null(status);
    }

    [Fact]
    public void ValidateDocument_UndefinedType_ReturnsInvalidDocumentType()
    {
        DocumentInput input = new DocumentInput((ExpiringDocumentType)99, "TC-1", null, null, new DateOnly(2027, 6, 30));
        UnitCommandStatus? status = UnitInputRules.ValidateDocument(input);
        Assert.Equal(UnitCommandStatus.InvalidDocumentType, status);
    }

    [Fact]
    public void ValidateDocument_FederalLicense_ReturnsInvalidDocumentType()
    {
        DocumentInput input = new DocumentInput(ExpiringDocumentType.FederalLicense, "LIC-1", null, null, new DateOnly(2027, 6, 30));
        UnitCommandStatus? status = UnitInputRules.ValidateDocument(input);
        Assert.Equal(UnitCommandStatus.InvalidDocumentType, status);
    }

    [Fact]
    public void ValidateDocument_EmptyNumber_ReturnsInvalidDocumentNumber()
    {
        DocumentInput input = new DocumentInput(ExpiringDocumentType.SctPermit, "", null, null, new DateOnly(2027, 6, 30));
        UnitCommandStatus? status = UnitInputRules.ValidateDocument(input);
        Assert.Equal(UnitCommandStatus.InvalidDocumentNumber, status);
    }

    [Fact]
    public void ValidateDocument_WithoutExpiry_ReturnsInvalidDocumentDates()
    {
        DocumentInput input = new DocumentInput(ExpiringDocumentType.SctPermit, "PER-1", null, null, null);
        UnitCommandStatus? status = UnitInputRules.ValidateDocument(input);
        Assert.Equal(UnitCommandStatus.InvalidDocumentDates, status);
    }

    [Fact]
    public void ValidateDocument_IssuedAfterItsExpiry_ReturnsInvalidDocumentDates()
    {
        DocumentInput input = new DocumentInput(ExpiringDocumentType.SctPermit, "PER-1", null, new DateOnly(2027, 7, 1), new DateOnly(2027, 6, 30));
        UnitCommandStatus? status = UnitInputRules.ValidateDocument(input);
        Assert.Equal(UnitCommandStatus.InvalidDocumentDates, status);
    }
}
