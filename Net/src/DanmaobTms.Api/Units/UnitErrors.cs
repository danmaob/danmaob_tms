using DanmaobTms.Api.Errors;
using DanmaobTms.Application.Units;
using Microsoft.AspNetCore.Http;

namespace DanmaobTms.Api.Units;

public static class UnitErrors
{
    public const string NotFoundCode = "not_found";

    public const string InvalidEconomicNumberCode = "invalid_economic_number";

    public const string InvalidUnitDescriptionCode = "invalid_unit_description";

    public const string InvalidPermitTypeCode = "invalid_permit_type";

    public const string InvalidPermitNumberCode = "invalid_permit_number";

    public const string InvalidVehicleConfigurationCode = "invalid_vehicle_configuration";

    public const string InvalidVehicleWeightCode = "invalid_vehicle_weight";

    public const string InvalidPlateCode = "invalid_plate";

    public const string InvalidModelYearCode = "invalid_model_year";

    public const string InvalidLiabilityInsuranceCode = "invalid_liability_insurance";

    public const string InvalidEnvironmentalInsuranceCode = "invalid_environmental_insurance";

    public const string InvalidLessorCode = "invalid_lessor";

    public const string EconomicNumberTakenCode = "economic_number_taken";

    public const string InvalidPageCode = "invalid_page";

    public const string InvalidDocumentTypeCode = "invalid_document_type";

    public const string InvalidDocumentNumberCode = "invalid_document_number";

    public const string InvalidDocumentIssuerCode = "invalid_document_issuer";

    public const string InvalidDocumentDatesCode = "invalid_document_dates";

    public const string InvalidUnitFilterCode = "invalid_unit_filter";

    public static UnitError Describe(UnitCommandStatus status)
    {
        if (status == UnitCommandStatus.NotFound)
        {
            return new UnitError(StatusCodes.Status404NotFound, NotFoundCode, ErrorMessageKeys.NotFound);
        }

        if (status == UnitCommandStatus.InvalidEconomicNumber)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidEconomicNumberCode, ErrorMessageKeys.InvalidEconomicNumber);
        }

        if (status == UnitCommandStatus.InvalidDescription)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidUnitDescriptionCode, ErrorMessageKeys.InvalidUnitDescription);
        }

        if (status == UnitCommandStatus.InvalidPermitType)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidPermitTypeCode, ErrorMessageKeys.InvalidPermitType);
        }

        if (status == UnitCommandStatus.InvalidPermitNumber)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidPermitNumberCode, ErrorMessageKeys.InvalidPermitNumber);
        }

        if (status == UnitCommandStatus.InvalidVehicleConfiguration)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidVehicleConfigurationCode, ErrorMessageKeys.InvalidVehicleConfiguration);
        }

        if (status == UnitCommandStatus.InvalidWeight)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidVehicleWeightCode, ErrorMessageKeys.InvalidVehicleWeight);
        }

        if (status == UnitCommandStatus.InvalidPlate)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidPlateCode, ErrorMessageKeys.InvalidPlate);
        }

        if (status == UnitCommandStatus.InvalidModelYear)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidModelYearCode, ErrorMessageKeys.InvalidModelYear);
        }

        if (status == UnitCommandStatus.InvalidLiabilityInsurance)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidLiabilityInsuranceCode, ErrorMessageKeys.InvalidLiabilityInsurance);
        }

        if (status == UnitCommandStatus.InvalidEnvironmentalInsurance)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidEnvironmentalInsuranceCode, ErrorMessageKeys.InvalidEnvironmentalInsurance);
        }

        if (status == UnitCommandStatus.InvalidLessor)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidLessorCode, ErrorMessageKeys.InvalidLessor);
        }

        if (status == UnitCommandStatus.EconomicNumberTaken)
        {
            return new UnitError(StatusCodes.Status409Conflict, EconomicNumberTakenCode, ErrorMessageKeys.EconomicNumberTaken);
        }

        if (status == UnitCommandStatus.InvalidPage)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidPageCode, ErrorMessageKeys.InvalidPage);
        }

        if (status == UnitCommandStatus.InvalidDocumentType)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidDocumentTypeCode, ErrorMessageKeys.InvalidDocumentType);
        }

        if (status == UnitCommandStatus.InvalidDocumentNumber)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidDocumentNumberCode, ErrorMessageKeys.InvalidDocumentNumber);
        }

        if (status == UnitCommandStatus.InvalidDocumentIssuer)
        {
            return new UnitError(StatusCodes.Status400BadRequest, InvalidDocumentIssuerCode, ErrorMessageKeys.InvalidDocumentIssuer);
        }

        return new UnitError(StatusCodes.Status400BadRequest, InvalidDocumentDatesCode, ErrorMessageKeys.InvalidDocumentDates);
    }
}
