using System.Linq;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Companies;

namespace DanmaobTms.Infrastructure.Platform;

public static class CompanyOnboardingRules
{
    public const int RfcMinLength = 12;

    public const int RfcMaxLength = 13;

    public const int EmailMaxLength = 256;

    public const int AdministratorNameMaxLength = 200;

    public static CompanyOnboardingInput Normalize(CompanyOnboardingInput input)
    {
        return new CompanyOnboardingInput(input.Rfc.Trim().ToUpperInvariant(), input.LegalName.Trim(), input.PostalCode.Trim(), input.ServiceOrderSeries.Trim().ToUpperInvariant(), input.TripSeries.Trim().ToUpperInvariant(), input.InvoiceSeries.Trim().ToUpperInvariant(), input.AdministratorEmail.Trim().ToLowerInvariant(), input.AdministratorName.Trim());
    }

    public static CompanyOnboardingStatus? Validate(CompanyOnboardingInput input)
    {
        if (IsValidRfc(input.Rfc) == false)
        {
            return CompanyOnboardingStatus.InvalidRfc;
        }

        if (CompanyRules.IsValidLegalName(input.LegalName) == false)
        {
            return CompanyOnboardingStatus.InvalidLegalName;
        }

        if (CompanyRules.IsValidPostalCode(input.PostalCode) == false)
        {
            return CompanyOnboardingStatus.InvalidPostalCode;
        }

        if (BranchRules.IsValidSeries(input.ServiceOrderSeries) == false)
        {
            return CompanyOnboardingStatus.InvalidSeries;
        }

        if (BranchRules.IsValidSeries(input.TripSeries) == false)
        {
            return CompanyOnboardingStatus.InvalidSeries;
        }

        if (BranchRules.IsValidSeries(input.InvoiceSeries) == false)
        {
            return CompanyOnboardingStatus.InvalidSeries;
        }

        if (IsValidEmail(input.AdministratorEmail) == false)
        {
            return CompanyOnboardingStatus.InvalidEmail;
        }

        if (input.AdministratorName.Length == 0)
        {
            return CompanyOnboardingStatus.InvalidAdministratorName;
        }

        if (input.AdministratorName.Length > AdministratorNameMaxLength)
        {
            return CompanyOnboardingStatus.InvalidAdministratorName;
        }

        return null;
    }

    public static bool IsValidRfc(string rfc)
    {
        return rfc.Length >= RfcMinLength && rfc.Length <= RfcMaxLength && rfc.All(IsRfcCharacter);
    }

    public static bool IsValidEmail(string email)
    {
        int atIndex = email.IndexOf('@');

        if (email.Length > EmailMaxLength)
        {
            return false;
        }

        if (atIndex <= 0)
        {
            return false;
        }

        if (atIndex == email.Length - 1)
        {
            return false;
        }

        if (atIndex != email.LastIndexOf('@'))
        {
            return false;
        }

        return email.Any(char.IsWhiteSpace) == false;
    }

    private static bool IsRfcCharacter(char character)
    {
        return char.IsAsciiLetterOrDigit(character) || character == '&' || character == '\u00d1';
    }
}
