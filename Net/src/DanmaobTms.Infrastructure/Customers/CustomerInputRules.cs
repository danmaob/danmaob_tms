using DanmaobTms.Application.Customers;
using DanmaobTms.Domain.Companies;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Infrastructure.Branches;

namespace DanmaobTms.Infrastructure.Customers;

public static class CustomerInputRules
{
    public static CustomerInput Normalize(CustomerInput input)
    {
        return new CustomerInput(input.Rfc.Trim().ToUpperInvariant(), input.LegalName.Trim(), input.TaxRegime.Trim(), input.FiscalPostalCode.Trim(), BranchInputRules.Clean(input.CfdiUse)?.ToUpperInvariant(), BranchInputRules.Clean(input.TaxResidence)?.ToUpperInvariant(), BranchInputRules.Clean(input.ForeignTaxId), input.CreditDays);
    }

    public static CustomerCommandStatus? Validate(CustomerInput input)
    {
        if (CustomerRules.IsValidRfc(input.Rfc) == false)
        {
            return CustomerCommandStatus.InvalidRfc;
        }

        if (CompanyRules.IsValidLegalName(input.LegalName) == false)
        {
            return CustomerCommandStatus.InvalidLegalName;
        }

        if (CompanyRules.IsValidTaxRegime(input.TaxRegime) == false)
        {
            return CustomerCommandStatus.InvalidTaxRegime;
        }

        if (CompanyRules.IsValidPostalCode(input.FiscalPostalCode) == false)
        {
            return CustomerCommandStatus.InvalidPostalCode;
        }

        if (CustomerRules.IsValidCfdiUse(input.CfdiUse) == false)
        {
            return CustomerCommandStatus.InvalidCfdiUse;
        }

        if (CustomerRules.IsValidForeignData(input.Rfc, input.TaxResidence, input.ForeignTaxId) == false)
        {
            return CustomerCommandStatus.InvalidForeignData;
        }

        if (input.CreditDays is int creditDays && CustomerRules.IsValidCreditDays(creditDays) == false)
        {
            return CustomerCommandStatus.InvalidCreditDays;
        }

        return null;
    }
}
