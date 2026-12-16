using System;
using DanmaobTms.Domain.Customers;
using Xunit;

namespace DanmaobTms.Tests.Domain.Customers;

public sealed class CustomerAddressTests
{
    private static readonly Guid TenantId = Guid.Parse("6e7f8a9b-0c1d-4e2f-9a3b-5c6d7e8f9a0b");
    private static readonly Guid CustomerId = Guid.Parse("7f8a9b0c-1d2e-4f3a-8b4c-6d7e8f9a0b1c");

    [Fact]
    public void Constructor_ValidData_KeepsTheAddressAsActive()
    {
        CustomerAddress address = new CustomerAddress(TenantId, CustomerId, "Planta Silao", "36100", "Av. Industrial", "120", null, "Parque Industrial", "Silao", "Guanajuato");
        Assert.Equal(CustomerId, address.CustomerId);
        Assert.Equal("Planta Silao", address.Name);
        Assert.Equal("36100", address.PostalCode);
        Assert.Equal("Av. Industrial", address.Street);
        Assert.Equal("120", address.ExteriorNumber);
        Assert.Null(address.InteriorNumber);
        Assert.Equal("Parque Industrial", address.Neighborhood);
        Assert.Equal("Silao", address.Municipality);
        Assert.Equal("Guanajuato", address.State);
        Assert.True(address.IsActive);
    }

    [Fact]
    public void Constructor_EmptyCustomer_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new CustomerAddress(TenantId, Guid.Empty, "Planta Silao", "36100", null, null, null, null, null, null));
        Assert.Equal("customerId", exception.ParamName);
        Assert.StartsWith("An address requires its customer.", exception.Message);
    }

    [Fact]
    public void Constructor_InvalidPostalCode_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new CustomerAddress(TenantId, CustomerId, "Planta Silao", "3610", null, null, null, null, null, null));
        Assert.Equal("name", exception.ParamName);
        Assert.StartsWith("The address of the customer is not valid.", exception.Message);
    }

    [Fact]
    public void Update_ValidData_ChangesTheAddress()
    {
        CustomerAddress address = new CustomerAddress(TenantId, CustomerId, "Planta Silao", "36100", "Av. Industrial", "120", null, "Parque Industrial", "Silao", "Guanajuato");
        address.Update("Bodega Leon", "37000", null, null, null, null, "Leon", "Guanajuato");
        Assert.Equal("Bodega Leon", address.Name);
        Assert.Equal("37000", address.PostalCode);
        Assert.Null(address.Street);
        Assert.Equal("Leon", address.Municipality);
    }

    [Fact]
    public void Deactivate_ActiveAddress_MarksItInactive()
    {
        CustomerAddress address = new CustomerAddress(TenantId, CustomerId, "Planta Silao", "36100", null, null, null, null, null, null);
        address.Deactivate();
        Assert.False(address.IsActive);
    }
}
