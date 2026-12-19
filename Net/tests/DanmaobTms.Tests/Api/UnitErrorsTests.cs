using DanmaobTms.Api.Units;
using DanmaobTms.Application.Units;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class UnitErrorsTests
{
    [Theory]
    [InlineData(UnitCommandStatus.NotFound, 404, "not_found", "Errors.NotFound")]
    [InlineData(UnitCommandStatus.InvalidEconomicNumber, 400, "invalid_economic_number", "Errors.InvalidEconomicNumber")]
    [InlineData(UnitCommandStatus.InvalidDescription, 400, "invalid_unit_description", "Errors.InvalidUnitDescription")]
    [InlineData(UnitCommandStatus.InvalidPermitType, 400, "invalid_permit_type", "Errors.InvalidPermitType")]
    [InlineData(UnitCommandStatus.InvalidPermitNumber, 400, "invalid_permit_number", "Errors.InvalidPermitNumber")]
    [InlineData(UnitCommandStatus.InvalidVehicleConfiguration, 400, "invalid_vehicle_configuration", "Errors.InvalidVehicleConfiguration")]
    [InlineData(UnitCommandStatus.InvalidWeight, 400, "invalid_vehicle_weight", "Errors.InvalidVehicleWeight")]
    [InlineData(UnitCommandStatus.InvalidPlate, 400, "invalid_plate", "Errors.InvalidPlate")]
    [InlineData(UnitCommandStatus.InvalidModelYear, 400, "invalid_model_year", "Errors.InvalidModelYear")]
    [InlineData(UnitCommandStatus.InvalidLiabilityInsurance, 400, "invalid_liability_insurance", "Errors.InvalidLiabilityInsurance")]
    [InlineData(UnitCommandStatus.InvalidEnvironmentalInsurance, 400, "invalid_environmental_insurance", "Errors.InvalidEnvironmentalInsurance")]
    [InlineData(UnitCommandStatus.InvalidLessor, 400, "invalid_lessor", "Errors.InvalidLessor")]
    [InlineData(UnitCommandStatus.EconomicNumberTaken, 409, "economic_number_taken", "Errors.EconomicNumberTaken")]
    [InlineData(UnitCommandStatus.InvalidPage, 400, "invalid_page", "Errors.InvalidPage")]
    [InlineData(UnitCommandStatus.InvalidDocumentType, 400, "invalid_document_type", "Errors.InvalidDocumentType")]
    [InlineData(UnitCommandStatus.InvalidDocumentNumber, 400, "invalid_document_number", "Errors.InvalidDocumentNumber")]
    [InlineData(UnitCommandStatus.InvalidDocumentIssuer, 400, "invalid_document_issuer", "Errors.InvalidDocumentIssuer")]
    [InlineData(UnitCommandStatus.InvalidDocumentDates, 400, "invalid_document_dates", "Errors.InvalidDocumentDates")]
    public void Describe_Status_ReturnsItsError(UnitCommandStatus status, int statusCode, string code, string messageKey)
    {
        UnitError error = UnitErrors.Describe(status);
        Assert.Equal(statusCode, error.StatusCode);
        Assert.Equal(code, error.Code);
        Assert.Equal(messageKey, error.MessageKey);
    }

    [Fact]
    public void InvalidUnitFilterCode_IsItsCode()
    {
        string code = UnitErrors.InvalidUnitFilterCode;
        Assert.Equal("invalid_unit_filter", code);
    }
}
