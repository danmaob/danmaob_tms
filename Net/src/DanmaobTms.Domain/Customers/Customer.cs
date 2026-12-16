using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Customers;

public class Customer : TenantOwnedEntity, IAudited

{
    public Customer(Guid tenantId, string rfc, string legalName, string taxRegime, string fiscalPostalCode, string? cfdiUse, string? taxResidence, string? foreignTaxId, int creditDays) : base(tenantId)
    {
        if (CustomerRules.IsValidFiscalData(rfc, legalName, taxRegime, fiscalPostalCode, cfdiUse, taxResidence, foreignTaxId) == false)
        {
            throw new ArgumentException("The fiscal data of the customer is not valid.", nameof(rfc));
        }

        if (CustomerRules.IsValidCreditDays(creditDays) == false)
        {
            throw new ArgumentException("The credit days go from 0 to 365.", nameof(creditDays));
        }

        Rfc = rfc;
        LegalName = legalName;
        TaxRegime = taxRegime;
        FiscalPostalCode = fiscalPostalCode;
        CfdiUse = cfdiUse;
        TaxResidence = taxResidence;
        ForeignTaxId = foreignTaxId;
        CreditDays = creditDays;
        IsActive = true;
    }

    protected Customer()
    {
        Rfc = string.Empty;
        LegalName = string.Empty;
        TaxRegime = string.Empty;
        FiscalPostalCode = string.Empty;
    }

    public string Rfc { get; private set; }

    public string LegalName { get; private set; }

    public string TaxRegime { get; private set; }

    public string FiscalPostalCode { get; private set; }

    public string? CfdiUse { get; private set; }

    public string? TaxResidence { get; private set; }

    public string? ForeignTaxId { get; private set; }

    public int CreditDays { get; private set; }

    public bool IsActive { get; private set; }

    public void Update(string rfc, string legalName, string taxRegime, string fiscalPostalCode, string? cfdiUse, string? taxResidence, string? foreignTaxId, int creditDays)
    {
        if (CustomerRules.IsValidFiscalData(rfc, legalName, taxRegime, fiscalPostalCode, cfdiUse, taxResidence, foreignTaxId) == false)
        {
            throw new ArgumentException("The fiscal data of the customer is not valid.", nameof(rfc));
        }

        if (CustomerRules.IsValidCreditDays(creditDays) == false)
        {
            throw new ArgumentException("The credit days go from 0 to 365.", nameof(creditDays));
        }

        Rfc = rfc;
        LegalName = legalName;
        TaxRegime = taxRegime;
        FiscalPostalCode = fiscalPostalCode;
        CfdiUse = cfdiUse;
        TaxResidence = taxResidence;
        ForeignTaxId = foreignTaxId;
        CreditDays = creditDays;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Reactivate()
    {
        IsActive = true;
    }
}
