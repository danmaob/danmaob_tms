using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Customers;

public class CustomerContact : TenantOwnedEntity, IAudited
{
    public CustomerContact(Guid tenantId, Guid customerId, string name, string? email, string? phone, bool isBilling) : base(tenantId)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("A contact requires its customer.", nameof(customerId));
        }

        if (ContactRules.IsValidName(name) == false)
        {
            throw new ArgumentException("A contact name has 1 to 200 characters.", nameof(name));
        }

        if (ContactRules.IsValidEmail(email) == false)
        {
            throw new ArgumentException("An email is null or a valid address of up to 256 characters.", nameof(email));
        }

        if (ContactRules.IsValidPhone(phone) == false)
        {
            throw new ArgumentException("A phone is null or has 1 to 30 digits, spaces, plus signs, hyphens or parentheses.", nameof(phone));
        }

        CustomerId = customerId;
        Name = name;
        Email = email;
        Phone = phone;
        IsBilling = isBilling;
    }

    protected CustomerContact()
    {
        Name = string.Empty;
    }

    public Guid CustomerId { get; private set; }

    public string Name { get; private set; }

    public string? Email { get; private set; }

    public string? Phone { get; private set; }

    public bool IsBilling { get; private set; }

    public void Update(string name, string? email, string? phone, bool isBilling)
    {
        if (ContactRules.IsValidName(name) == false)
        {
            throw new ArgumentException("A contact name has 1 to 200 characters.", nameof(name));
        }

        if (ContactRules.IsValidEmail(email) == false)
        {
            throw new ArgumentException("An email is null or a valid address of up to 256 characters.", nameof(email));
        }

        if (ContactRules.IsValidPhone(phone) == false)
        {
            throw new ArgumentException("A phone is null or has 1 to 30 digits, spaces, plus signs, hyphens or parentheses.", nameof(phone));
        }

        Name = name;
        Email = email;
        Phone = phone;
        IsBilling = isBilling;
    }
}
