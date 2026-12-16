using System;
using DanmaobTms.Domain.Common;
using DanmaobTms.Domain.Customers;
using Xunit;

namespace DanmaobTms.Tests.Domain.Customers;

public sealed class CustomerTests
{
    private static readonly Guid TenantId = Guid.Parse("2a3b4c5d-6e7f-4a8b-9c0d-1e2f3a4b5c6d");

    [Fact]
    public void Constructor_ValidData_KeepsTheCustomerAsActive()
    {
        Customer customer = new Customer(TenantId, "ABC010101AB1", "Transportes del Bajio", "601", "37000", "G03", null, null, 30);
        Assert.Equal(TenantId, customer.TenantId);
        Assert.Equal("ABC010101AB1", customer.Rfc);
        Assert.Equal("Transportes del Bajio", customer.LegalName);
        Assert.Equal("601", customer.TaxRegime);
        Assert.Equal("37000", customer.FiscalPostalCode);
        Assert.Equal("G03", customer.CfdiUse);
        Assert.Null(customer.TaxResidence);
        Assert.Null(customer.ForeignTaxId);
        Assert.Equal(30, customer.CreditDays);
        Assert.True(customer.IsActive);
    }

    [Fact]
    public void Constructor_ForeignCustomer_KeepsItsForeignData()
    {
        Customer customer = new Customer(TenantId, "XEXX010101000", "Freight Lines Inc", "616", "37000", "S01", "USA", "123456789", 0);
        Assert.Equal("USA", customer.TaxResidence);
        Assert.Equal("123456789", customer.ForeignTaxId);
        Assert.Equal(0, customer.CreditDays);
    }

    [Fact]
    public void Constructor_InvalidFiscalData_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Customer(TenantId, "ABC010101AB1", "Transportes del Bajio", "601", "3700", null, null, null, 30));
        Assert.Equal("rfc", exception.ParamName);
        Assert.StartsWith("The fiscal data of the customer is not valid.", exception.Message);
    }

    [Fact]
    public void Constructor_CreditDaysOutOfRange_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Customer(TenantId, "ABC010101AB1", "Transportes del Bajio", "601", "37000", null, null, null, 366));
        Assert.Equal("creditDays", exception.ParamName);
        Assert.StartsWith("The credit days go from 0 to 365.", exception.Message);
    }

    [Fact]
    public void Update_ValidData_ChangesTheCustomer()
    {
        Customer customer = new Customer(TenantId, "ABC010101AB1", "Transportes del Bajio", "601", "37000", "G03", null, null, 30);
        customer.Update("ABC010101AB2", "Transportes del Centro", "612", "36500", null, null, null, 15);
        Assert.Equal("ABC010101AB2", customer.Rfc);
        Assert.Equal("Transportes del Centro", customer.LegalName);
        Assert.Equal("612", customer.TaxRegime);
        Assert.Equal("36500", customer.FiscalPostalCode);
        Assert.Null(customer.CfdiUse);
        Assert.Equal(15, customer.CreditDays);
    }

    [Fact]
    public void Update_InvalidCreditDays_KeepsThePreviousData()
    {
        Customer customer = new Customer(TenantId, "ABC010101AB1", "Transportes del Bajio", "601", "37000", "G03", null, null, 30);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => customer.Update("ABC010101AB2", "Transportes del Centro", "612", "36500", null, null, null, -1));
        Assert.Equal("creditDays", exception.ParamName);
        Assert.Equal("ABC010101AB1", customer.Rfc);
        Assert.Equal(30, customer.CreditDays);
    }

    [Fact]
    public void Deactivate_ThenReactivate_ChangesIsActive()
    {
        Customer customer = new Customer(TenantId, "ABC010101AB1", "Transportes del Bajio", "601", "37000", "G03", null, null, 30);
        customer.Deactivate();
        bool activeAfterDeactivate = customer.IsActive;
        customer.Reactivate();
        Assert.False(activeAfterDeactivate);
        Assert.True(customer.IsActive);
    }

    [Fact]
    public void Customer_IsAuditedAndOwnedByTheCompany()
    {
        Customer customer = new Customer(TenantId, "ABC010101AB1", "Transportes del Bajio", "601", "37000", "G03", null, null, 30);
        Assert.IsAssignableFrom<IAudited>(customer);
        Assert.IsAssignableFrom<ITenantOwned>(customer);
    }
}
