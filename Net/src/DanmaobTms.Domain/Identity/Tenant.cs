using System;
using System.Linq;
using DanmaobTms.Domain.Common;
using DanmaobTms.Domain.Companies;

namespace DanmaobTms.Domain.Identity;

public class Tenant : Entity, IAudited
{
    public Guid CustomerAccountId { get; private set; }
    public string Rfc { get; private set; }
    public string LegalName { get; private set; }
    public bool IsActive { get; private set; }
    public string? TaxRegime { get; private set; }
    public string? FiscalPostalCode { get; private set; }
    public string TimeZoneId { get; private set; }

    public Tenant(Guid customerAccountId, string rfc, string legalName)
    {
        if (customerAccountId == Guid.Empty)
        {
            throw new ArgumentException("A company requires a customer account.", nameof(customerAccountId));
        }

        if (string.IsNullOrWhiteSpace(rfc))
        {
            throw new ArgumentException("A company requires an RFC.", nameof(rfc));
        }

        string normalizedRfc = rfc.Trim().ToUpperInvariant();

        if (normalizedRfc.Length != 12 && normalizedRfc.Length != 13)
        {
            throw new ArgumentException("An RFC has 12 or 13 characters.", nameof(rfc));
        }

        if (string.IsNullOrWhiteSpace(legalName))
        {
            throw new ArgumentException("A company requires a legal name.", nameof(legalName));
        }

        CustomerAccountId = customerAccountId;
        Rfc = normalizedRfc;
        LegalName = legalName.Trim();
        IsActive = true;
        TimeZoneId = CompanyTimeZones.Default;
    }

    protected Tenant()
    {
        Rfc = string.Empty;
        LegalName = string.Empty;
        TimeZoneId = string.Empty;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void UpdateFiscalData(string legalName, string taxRegime, string fiscalPostalCode)
    {
        string trimmedLegalName = legalName.Trim();

        if (CompanyRules.IsValidLegalName(trimmedLegalName) == false)
        {
            throw new ArgumentException("A legal name has 1 to 300 characters.", nameof(legalName));
        }

        if (CompanyRules.IsValidTaxRegime(taxRegime) == false)
        {
            throw new ArgumentException("A tax regime is a code of 3 digits.", nameof(taxRegime));
        }

        if (CompanyRules.IsValidPostalCode(fiscalPostalCode) == false)
        {
            throw new ArgumentException("A postal code has 5 digits.", nameof(fiscalPostalCode));
        }

        LegalName = trimmedLegalName;
        TaxRegime = taxRegime;
        FiscalPostalCode = fiscalPostalCode;
    }

    public void ChangeTimeZone(string timeZoneId)
    {
        if (CompanyTimeZones.All.Contains(timeZoneId) == false)
        {
            throw new ArgumentException("The time zone is not supported.", nameof(timeZoneId));
        }

        TimeZoneId = timeZoneId;
    }
}
