using System;
using DanmaobTms.Application.Units;
using DanmaobTms.Domain.Documents;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Branches;

namespace DanmaobTms.Infrastructure.Units;

public static class UnitInputRules
{
    public static UnitDetails Normalize(UnitDetails details)
    {
        return new UnitDetails(details.EconomicNumber.Trim(), BranchInputRules.Clean(details.Brand), BranchInputRules.Clean(details.Model), ToKey(details.PermitType), details.PermitNumber.Trim(), ToKey(details.VehicleConfiguration), details.WeightTons, ToPlate(details.Plate), details.ModelYear, details.LiabilityInsurer.Trim(), details.LiabilityPolicy.Trim(), BranchInputRules.Clean(details.EnvironmentalInsurer), BranchInputRules.Clean(details.EnvironmentalPolicy), details.Ownership, NormalizeLessor(details.Lessor));
    }

    public static UnitLessor? NormalizeLessor(UnitLessor? lessor)
    {
        if (lessor is null)
        {
            return null;
        }

        return new UnitLessor(lessor.Name.Trim(), BranchInputRules.Clean(lessor.Rfc)?.ToUpperInvariant(), BranchInputRules.Clean(lessor.ForeignTaxId), BranchInputRules.Clean(lessor.TaxResidence)?.ToUpperInvariant(), ToKey(lessor.TransportPart));
    }

    public static string ToKey(string value)
    {
        return value.Trim().ToUpperInvariant();
    }

    public static string ToPlate(string value)
    {
        return value.Replace("-", string.Empty).Replace(" ", string.Empty).ToUpperInvariant();
    }

    public static UnitCommandStatus? Validate(UnitDetails details)
    {
        UnitField? invalidField = UnitRules.FindInvalidField(details);

        if (invalidField is null)
        {
            return null;
        }

        return ToStatus(invalidField.Value);
    }

    public static UnitCommandStatus ToStatus(UnitField field)
    {
        if (field == UnitField.EconomicNumber)
        {
            return UnitCommandStatus.InvalidEconomicNumber;
        }

        if (field == UnitField.Description)
        {
            return UnitCommandStatus.InvalidDescription;
        }

        if (field == UnitField.PermitType)
        {
            return UnitCommandStatus.InvalidPermitType;
        }

        if (field == UnitField.PermitNumber)
        {
            return UnitCommandStatus.InvalidPermitNumber;
        }

        if (field == UnitField.VehicleConfiguration)
        {
            return UnitCommandStatus.InvalidVehicleConfiguration;
        }

        if (field == UnitField.Weight)
        {
            return UnitCommandStatus.InvalidWeight;
        }

        if (field == UnitField.Plate)
        {
            return UnitCommandStatus.InvalidPlate;
        }

        if (field == UnitField.ModelYear)
        {
            return UnitCommandStatus.InvalidModelYear;
        }

        if (field == UnitField.LiabilityInsurance)
        {
            return UnitCommandStatus.InvalidLiabilityInsurance;
        }

        if (field == UnitField.EnvironmentalInsurance)
        {
            return UnitCommandStatus.InvalidEnvironmentalInsurance;
        }

        return UnitCommandStatus.InvalidLessor;
    }

    public static DocumentInput NormalizeDocument(DocumentInput input)
    {
        return new DocumentInput(input.DocumentType, input.Number.Trim(), BranchInputRules.Clean(input.Issuer), input.IssuedOn, input.ExpiresOn);
    }

    public static UnitCommandStatus? ValidateDocument(DocumentInput input)
    {
        if (Enum.IsDefined(input.DocumentType) == false)
        {
            return UnitCommandStatus.InvalidDocumentType;
        }

        if (ExpiringDocumentRules.AppliesTo(input.DocumentType, DocumentOwnerKind.Unit) == false)
        {
            return UnitCommandStatus.InvalidDocumentType;
        }

        if (ExpiringDocumentRules.IsValidNumber(input.Number) == false)
        {
            return UnitCommandStatus.InvalidDocumentNumber;
        }

        if (ExpiringDocumentRules.IsValidIssuer(input.Issuer) == false)
        {
            return UnitCommandStatus.InvalidDocumentIssuer;
        }

        if (input.ExpiresOn is null)
        {
            return UnitCommandStatus.InvalidDocumentDates;
        }

        if (input.IssuedOn is not null && input.IssuedOn.Value > input.ExpiresOn.Value)
        {
            return UnitCommandStatus.InvalidDocumentDates;
        }

        return null;
    }
}
