using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Customers;

public class CustomerAddress : TenantOwnedEntity, IAudited
{
    public CustomerAddress(Guid tenantId, Guid customerId, string name, string postalCode, string? street, string? exteriorNumber, string? interiorNumber, string? neighborhood, string? municipality, string? state) : base(tenantId)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("An address requires its customer.", nameof(customerId));
        }

        if (CustomerRules.IsValidAddress(name, postalCode, street, exteriorNumber, interiorNumber, neighborhood, municipality, state) == false)
        {
            throw new ArgumentException("The address of the customer is not valid.", nameof(name));
        }

        CustomerId = customerId;
        Name = name;
        PostalCode = postalCode;
        Street = street;
        ExteriorNumber = exteriorNumber;
        InteriorNumber = interiorNumber;
        Neighborhood = neighborhood;
        Municipality = municipality;
        State = state;
        IsActive = true;
    }

    protected CustomerAddress()
    {
        Name = string.Empty;
        PostalCode = string.Empty;
    }

    public Guid CustomerId { get; private set; }

    public string Name { get; private set; }

    public string PostalCode { get; private set; }

    public string? Street { get; private set; }

    public string? ExteriorNumber { get; private set; }

    public string? InteriorNumber { get; private set; }

    public string? Neighborhood { get; private set; }

    public string? Municipality { get; private set; }

    public string? State { get; private set; }

    public bool IsActive { get; private set; }

    public void Update(string name, string postalCode, string? street, string? exteriorNumber, string? interiorNumber, string? neighborhood, string? municipality, string? state)
    {
        if (CustomerRules.IsValidAddress(name, postalCode, street, exteriorNumber, interiorNumber, neighborhood, municipality, state) == false)
        {
            throw new ArgumentException("The address of the customer is not valid.", nameof(name));
        }

        Name = name;
        PostalCode = postalCode;
        Street = street;
        ExteriorNumber = exteriorNumber;
        InteriorNumber = interiorNumber;
        Neighborhood = neighborhood;
        Municipality = municipality;
        State = state;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
