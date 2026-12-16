using DanmaobTms.Application.Customers;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Infrastructure.Branches;

namespace DanmaobTms.Infrastructure.Customers;

public static class ContactInputRules
{
    public static ContactInput Normalize(ContactInput input)
    {
        return new ContactInput(input.Name.Trim(), BranchInputRules.Clean(input.Email)?.ToLowerInvariant(), BranchInputRules.Clean(input.Phone), input.IsBilling);
    }

    public static CustomerCommandStatus? Validate(ContactInput input)
    {
        if (ContactRules.IsValidName(input.Name) == false)
        {
            return CustomerCommandStatus.InvalidContactName;
        }
        if (ContactRules.IsValidEmail(input.Email) == false)
        {
            return CustomerCommandStatus.InvalidEmail;
        }
        if (ContactRules.IsValidPhone(input.Phone) == false)
        {
            return CustomerCommandStatus.InvalidPhone;
        }
        return null;
    }
}
