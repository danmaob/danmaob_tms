using System;
using DanmaobTms.Domain.Common;
using DanmaobTms.Domain.Companies;

namespace DanmaobTms.Domain.Branches;

public class Branch : TenantOwnedEntity, IAudited
{
    public Branch(Guid tenantId, string name, bool isMain, string postalCode) : base(tenantId)
    {
        string trimmedName = name.Trim();
        if (BranchRules.IsValidName(trimmedName) == false)
        {
            throw new ArgumentException("A branch name has 1 to 100 characters.", nameof(name));
        }
        if (CompanyRules.IsValidPostalCode(postalCode) == false)
        {
            throw new ArgumentException("A postal code has 5 digits.", nameof(postalCode));
        }
        Name = trimmedName;
        IsMain = isMain;
        PostalCode = postalCode;
        IsActive = true;
    }

    protected Branch()
    {
        Name = string.Empty;
        PostalCode = string.Empty;
    }

    public string Name { get; private set; }

    public bool IsMain { get; private set; }

    public string PostalCode { get; private set; }

    public string? Street { get; private set; }

    public string? ExteriorNumber { get; private set; }

    public string? InteriorNumber { get; private set; }

    public string? Neighborhood { get; private set; }

    public string? Municipality { get; private set; }

    public string? State { get; private set; }

    public bool IsActive { get; private set; }

    public void UpdateDetails(string name, string postalCode)
    {
        string trimmedName = name.Trim();
        if (BranchRules.IsValidName(trimmedName) == false)
        {
            throw new ArgumentException("A branch name has 1 to 100 characters.", nameof(name));
        }
        if (CompanyRules.IsValidPostalCode(postalCode) == false)
        {
            throw new ArgumentException("A postal code has 5 digits.", nameof(postalCode));
        }
        Name = trimmedName;
        PostalCode = postalCode;
    }

    public void UpdateAddress(string? street, string? exteriorNumber, string? interiorNumber, string? neighborhood, string? municipality, string? state)
    {
        if (BranchRules.IsValidAddressPart(street, BranchRules.AddressMaxLength) == false)
        {
            throw new ArgumentException("An address part is null or has 1 to 100 characters.", nameof(street));
        }
        if (BranchRules.IsValidAddressPart(exteriorNumber, BranchRules.NumberMaxLength) == false)
        {
            throw new ArgumentException("A number is null or has 1 to 30 characters.", nameof(exteriorNumber));
        }
        if (BranchRules.IsValidAddressPart(interiorNumber, BranchRules.NumberMaxLength) == false)
        {
            throw new ArgumentException("A number is null or has 1 to 30 characters.", nameof(interiorNumber));
        }
        if (BranchRules.IsValidAddressPart(neighborhood, BranchRules.AddressMaxLength) == false)
        {
            throw new ArgumentException("An address part is null or has 1 to 100 characters.", nameof(neighborhood));
        }
        if (BranchRules.IsValidAddressPart(municipality, BranchRules.AddressMaxLength) == false)
        {
            throw new ArgumentException("An address part is null or has 1 to 100 characters.", nameof(municipality));
        }
        if (BranchRules.IsValidAddressPart(state, BranchRules.AddressMaxLength) == false)
        {
            throw new ArgumentException("An address part is null or has 1 to 100 characters.", nameof(state));
        }
        Street = street;
        ExteriorNumber = exteriorNumber;
        InteriorNumber = interiorNumber;
        Neighborhood = neighborhood;
        Municipality = municipality;
        State = state;
    }

    public void Deactivate()
    {
        if (IsMain)
        {
            throw new InvalidOperationException("The main branch cannot be deactivated.");
        }
        IsActive = false;
    }
}
