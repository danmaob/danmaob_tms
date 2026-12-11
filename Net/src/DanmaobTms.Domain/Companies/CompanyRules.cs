using System.Linq;

namespace DanmaobTms.Domain.Companies;

public static class CompanyRules
{
    public const int LegalNameMaxLength = 300;

    public const int TaxRegimeLength = 3;

    public const int PostalCodeLength = 5;

    public static bool IsValidLegalName(string legalName)
    {
        return legalName.Length > 0 && legalName.Length <= LegalNameMaxLength;
    }

    public static bool IsValidTaxRegime(string taxRegime)
    {
        return taxRegime.Length == TaxRegimeLength && taxRegime.All(char.IsAsciiDigit);
    }

    public static bool IsValidPostalCode(string postalCode)
    {
        return postalCode.Length == PostalCodeLength && postalCode.All(char.IsAsciiDigit);
    }
}
