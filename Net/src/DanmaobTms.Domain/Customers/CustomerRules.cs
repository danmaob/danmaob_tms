using System.Linq;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Companies;

namespace DanmaobTms.Domain.Customers;

public static class CustomerRules
{
    public const string ForeignRfc = "XEXX010101000";

    public const string GeneralPublicRfc = "XAXX010101000";

    public const string MexicoCountryCode = "MEX";

    public const int RfcMinLength = 12;

    public const int RfcMaxLength = 13;

    public const int CfdiUseLength = 3;

    public const int CountryCodeLength = 3;

    public const int ForeignTaxIdMaxLength = 40;

    public const int AddressNameMaxLength = 100;

    public const int MaxCreditDays = 365;

    public const int DefaultCreditDays = 30;

    public static bool IsValidRfc(string rfc)
    {
        return rfc.Length >= RfcMinLength && rfc.Length <= RfcMaxLength && rfc.All(IsRfcCharacter);
    }

    public static bool IsGenericRfc(string rfc)
    {
        return rfc == ForeignRfc || rfc == GeneralPublicRfc;
    }

    public static bool IsValidCfdiUse(string? cfdiUse)
    {
        if (cfdiUse is null)
        {
            return true;
        }

        return cfdiUse.Length == CfdiUseLength && cfdiUse.All(char.IsAsciiLetterOrDigit);
    }

    public static bool IsValidForeignData(string rfc, string? taxResidence, string? foreignTaxId)
    {
        if (rfc != ForeignRfc)
        {
            return taxResidence is null && foreignTaxId is null;
        }

        if (taxResidence is null)
        {
            return false;
        }

        if (foreignTaxId is null)
        {
            return false;
        }

        return taxResidence.Length == CountryCodeLength && taxResidence.All(char.IsAsciiLetterUpper) && taxResidence != MexicoCountryCode && foreignTaxId.Length > 0 && foreignTaxId.Length <= ForeignTaxIdMaxLength;
    }

    public static bool IsValidCreditDays(int creditDays)
    {
        return creditDays >= 0 && creditDays <= MaxCreditDays;
    }

    public static bool IsValidFiscalData(string rfc, string legalName, string taxRegime, string fiscalPostalCode, string? cfdiUse, string? taxResidence, string? foreignTaxId)
    {
        return IsValidRfc(rfc) && CompanyRules.IsValidLegalName(legalName) && CompanyRules.IsValidTaxRegime(taxRegime) && CompanyRules.IsValidPostalCode(fiscalPostalCode) && IsValidCfdiUse(cfdiUse) && IsValidForeignData(rfc, taxResidence, foreignTaxId);
    }

    public static bool IsValidAddressName(string name)
    {
        return name.Length > 0 && name.Length <= AddressNameMaxLength;
    }

    public static bool IsValidAddress(string name, string postalCode, string? street, string? exteriorNumber, string? interiorNumber, string? neighborhood, string? municipality, string? state)
    {
        return IsValidAddressName(name) && CompanyRules.IsValidPostalCode(postalCode) && BranchRules.IsValidAddressPart(street, BranchRules.AddressMaxLength) && BranchRules.IsValidAddressPart(exteriorNumber, BranchRules.NumberMaxLength) && BranchRules.IsValidAddressPart(interiorNumber, BranchRules.NumberMaxLength) && BranchRules.IsValidAddressPart(neighborhood, BranchRules.AddressMaxLength) && BranchRules.IsValidAddressPart(municipality, BranchRules.AddressMaxLength) && BranchRules.IsValidAddressPart(state, BranchRules.AddressMaxLength);
    }

    private static bool IsRfcCharacter(char character)
    {
        return char.IsAsciiLetterOrDigit(character) || character == '&' || character == '\u00d1';
    }
}
