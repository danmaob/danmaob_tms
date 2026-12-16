using System;
using DanmaobTms.Domain.Customers;
using Xunit;

namespace DanmaobTms.Tests.Domain.Customers;

public sealed class CustomerContactTests
{
    private static readonly Guid TenantId = Guid.Parse("4c5d6e7f-8a9b-4c0d-9e1f-3a4b5c6d7e8f");
    private static readonly Guid CustomerId = Guid.Parse("5d6e7f8a-9b0c-4d1e-8f2a-4b5c6d7e8f9a");

    [Fact]
    public void Constructor_ValidData_KeepsTheContact()
    {
        CustomerContact contact = new CustomerContact(TenantId, CustomerId, "Maria Lopez", "cobranza@cliente.mx", "+52 462 123 4567", true);
        Assert.Equal(TenantId, contact.TenantId);
        Assert.Equal(CustomerId, contact.CustomerId);
        Assert.Equal("Maria Lopez", contact.Name);
        Assert.Equal("cobranza@cliente.mx", contact.Email);
        Assert.Equal("+52 462 123 4567", contact.Phone);
        Assert.True(contact.IsBilling);
    }

    [Fact]
    public void Constructor_EmptyCustomer_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new CustomerContact(TenantId, Guid.Empty, "Maria Lopez", null, null, false));
        Assert.Equal("customerId", exception.ParamName);
        Assert.StartsWith("A contact requires its customer.", exception.Message);
    }

    [Fact]
    public void Constructor_InvalidEmail_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new CustomerContact(TenantId, CustomerId, "Maria Lopez", "cobranza", null, false));
        Assert.Equal("email", exception.ParamName);
        Assert.StartsWith("An email is null or a valid address of up to 256 characters.", exception.Message);
    }

    [Fact]
    public void Constructor_InvalidPhone_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new CustomerContact(TenantId, CustomerId, "Maria Lopez", null, "462.123", false));
        Assert.Equal("phone", exception.ParamName);
        Assert.StartsWith("A phone is null or has 1 to 30 digits, spaces, plus signs, hyphens or parentheses.", exception.Message);
    }

    [Fact]
    public void Update_ValidData_ChangesTheContact()
    {
        CustomerContact contact = new CustomerContact(TenantId, CustomerId, "Maria Lopez", "cobranza@cliente.mx", "+52 462 123 4567", true);
        contact.Update("Juan Perez", null, null, false);
        Assert.Equal("Juan Perez", contact.Name);
        Assert.Null(contact.Email);
        Assert.Null(contact.Phone);
        Assert.False(contact.IsBilling);
    }

    [Fact]
    public void Update_EmptyName_KeepsThePreviousContact()
    {
        CustomerContact contact = new CustomerContact(TenantId, CustomerId, "Maria Lopez", "cobranza@cliente.mx", null, true);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => contact.Update("", null, null, false));
        Assert.Equal("name", exception.ParamName);
        Assert.Equal("Maria Lopez", contact.Name);
    }
}
