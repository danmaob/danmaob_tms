using System;
using System.Linq;
using DanmaobTms.Domain.Customers;

namespace DanmaobTms.Domain.Units;

public static class UnitRules
{
    public const int EconomicNumberMaxLength = 20;
    public const int DescriptionMaxLength = 50;
    public const int CatalogKeyMaxLength = 50;
    public const int PermitNumberMaxLength = 50;
    public const int PlateMinLength = 5;
    public const int PlateMaxLength = 7;
    public const int MinModelYear = 1900;
    public const int MaxModelYear = 2099;
    public const decimal MinWeightTons = 0.01m;
    public const decimal MaxWeightTons = 999.99m;
    public const int InsurerMinLength = 3;
    public const int InsurerMaxLength = 50;
    public const int PolicyMinLength = 3;
    public const int PolicyMaxLength = 30;
    public const int LessorNameMaxLength = 254;
    public const int ForeignTaxIdMinLength = 6;
    public const int ForeignTaxIdMaxLength = 40;

    public static bool IsValidText(string value, int minLength, int maxLength)
    {
        return value.Length >= minLength && value.Length <= maxLength && value.Contains('|') == false && value.Trim() == value;
    }

    public static bool IsValidDescription(string? description)
    {
        return description is null || IsValidText(description, 1, DescriptionMaxLength);
    }

    public static bool IsValidCatalogKey(string key)
    {
        return key.Length >= 1 && key.Length <= CatalogKeyMaxLength && key.All(IsKeyCharacter);
    }

    public static bool IsValidPlate(string plate)
    {
        return plate.Length >= PlateMinLength && plate.Length <= PlateMaxLength && plate.All(IsKeyCharacter);
    }

    public static bool IsValidModelYear(int modelYear)
    {
        return modelYear >= MinModelYear && modelYear <= MaxModelYear;
    }

    public static bool IsValidWeight(decimal weightTons)
    {
        return weightTons >= MinWeightTons && weightTons <= MaxWeightTons && decimal.Round(weightTons, 2) == weightTons;
    }

    public static bool IsValidEnvironmentalInsurance(string? insurer, string? policy)
    {
        if (insurer is null && policy is null)
        {
            return true;
        }

        if (insurer is null)
        {
            return false;
        }

        if (policy is null)
        {
            return false;
        }

        return IsValidText(insurer, InsurerMinLength, InsurerMaxLength) && IsValidText(policy, PolicyMinLength, PolicyMaxLength);
    }

    public static bool IsValidLessor(UnitOwnership ownership, UnitLessor? lessor)
    {
        if (Enum.IsDefined(ownership) == false)
        {
            return false;
        }

        if (ownership == UnitOwnership.Owned)
        {
            return lessor is null;
        }

        if (lessor is null)
        {
            return false;
        }

        if (IsValidText(lessor.Name, 1, LessorNameMaxLength) == false)
        {
            return false;
        }

        if (IsValidCatalogKey(lessor.TransportPart) == false)
        {
            return false;
        }

        if (lessor.Rfc is not null)
        {
            return lessor.ForeignTaxId is null && lessor.TaxResidence is null && CustomerRules.IsValidRfc(lessor.Rfc);
        }

        return lessor.ForeignTaxId is not null && lessor.TaxResidence is not null && IsValidText(lessor.ForeignTaxId, ForeignTaxIdMinLength, ForeignTaxIdMaxLength) && lessor.TaxResidence.Length == CustomerRules.CountryCodeLength && lessor.TaxResidence.All(char.IsAsciiLetterUpper) && lessor.TaxResidence != CustomerRules.MexicoCountryCode;
    }

    public static UnitField? FindInvalidField(UnitDetails details)
    {
        if (IsValidText(details.EconomicNumber, 1, EconomicNumberMaxLength) == false)
        {
            return UnitField.EconomicNumber;
        }

        if (IsValidDescription(details.Brand) == false)
        {
            return UnitField.Description;
        }

        if (IsValidDescription(details.Model) == false)
        {
            return UnitField.Description;
        }

        if (IsValidCatalogKey(details.PermitType) == false)
        {
            return UnitField.PermitType;
        }

        if (IsValidText(details.PermitNumber, 1, PermitNumberMaxLength) == false)
        {
            return UnitField.PermitNumber;
        }

        if (IsValidCatalogKey(details.VehicleConfiguration) == false)
        {
            return UnitField.VehicleConfiguration;
        }

        if (IsValidWeight(details.WeightTons) == false)
        {
            return UnitField.Weight;
        }

        if (IsValidPlate(details.Plate) == false)
        {
            return UnitField.Plate;
        }

        if (IsValidModelYear(details.ModelYear) == false)
        {
            return UnitField.ModelYear;
        }

        if (IsValidText(details.LiabilityInsurer, InsurerMinLength, InsurerMaxLength) == false)
        {
            return UnitField.LiabilityInsurance;
        }

        if (IsValidText(details.LiabilityPolicy, PolicyMinLength, PolicyMaxLength) == false)
        {
            return UnitField.LiabilityInsurance;
        }

        if (IsValidEnvironmentalInsurance(details.EnvironmentalInsurer, details.EnvironmentalPolicy) == false)
        {
            return UnitField.EnvironmentalInsurance;
        }

        if (IsValidLessor(details.Ownership, details.Lessor) == false)
        {
            return UnitField.Lessor;
        }

        return null;
    }

    private static bool IsKeyCharacter(char character)
    {
        return char.IsAsciiLetterUpper(character) || char.IsAsciiDigit(character);
    }
}
