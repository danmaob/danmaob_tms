using DanmaobTms.Application.Customers;
using DanmaobTms.Domain.Companies;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Infrastructure.Branches;

namespace DanmaobTms.Infrastructure.Customers;

public static class AddressInputRules
{
    public static AddressInput Normalize(AddressInput input)
    {
        return new AddressInput(input.Name.Trim(), input.PostalCode.Trim(), BranchInputRules.Clean(input.Street), BranchInputRules.Clean(input.ExteriorNumber), BranchInputRules.Clean(input.InteriorNumber), BranchInputRules.Clean(input.Neighborhood), BranchInputRules.Clean(input.Municipality), BranchInputRules.Clean(input.State));
    }

    public static CustomerCommandStatus? Validate(AddressInput input)
    {
        if (CustomerRules.IsValidAddressName(input.Name) == false)
        {
            return CustomerCommandStatus.InvalidAddressName;
        }
        if (CompanyRules.IsValidPostalCode(input.PostalCode) == false)
        {
            return CustomerCommandStatus.InvalidPostalCode;
        }
        if (CustomerRules.IsValidAddress(input.Name, input.PostalCode, input.Street, input.ExteriorNumber, input.InteriorNumber, input.Neighborhood, input.Municipality, input.State) == false)
        {
            return CustomerCommandStatus.InvalidAddress;
        }
        return null;
    }
}
