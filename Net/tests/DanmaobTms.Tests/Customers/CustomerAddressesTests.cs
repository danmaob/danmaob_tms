using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Customers;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Infrastructure.Customers;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Customers;

public sealed class CustomerAddressesTests
{
    private static readonly Guid TenantA = Guid.Parse("9f0a1b2c-3d4e-4f5a-8b6c-8d9e0f1a2b3c");

    [Fact]
    public async Task List_CustomerWithAddresses_ReturnsOnlyActiveOnesByName()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        await CustomerDatabase.SeedAddressAsync(options, TenantA, customer.Id, "Planta Silao");
        await CustomerDatabase.SeedAddressAsync(options, TenantA, customer.Id, "Bodega Leon");
        CustomerAddress closed = await CustomerDatabase.SeedAddressAsync(options, TenantA, customer.Id, "Patio Celaya");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerAddresses customerAddresses = new CustomerAddresses(context, new FixedCurrentTenant(TenantA));
        await customerAddresses.DeactivateAsync(customer.Id, closed.Id, CancellationToken.None);
        IReadOnlyList<AddressSummary>? addresses = await customerAddresses.ListAsync(customer.Id, CancellationToken.None);
        Assert.NotNull(addresses);
        Assert.Equal(2, addresses.Count);
        Assert.Equal("Bodega Leon", addresses[0].Name);
        Assert.Equal("Planta Silao", addresses[1].Name);
    }

    [Fact]
    public async Task Create_ValidInput_SavesTheNormalizedAddress()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerAddresses customerAddresses = new CustomerAddresses(context, new FixedCurrentTenant(TenantA));
        AddressCommandResult result = await customerAddresses.CreateAsync(customer.Id, new AddressInput(" Planta Silao ", "36100", "Av. Industrial", " ", null, null, "Silao", "Guanajuato"), CancellationToken.None);
        AddressSummary? address = result.Address;
        Assert.Equal(CustomerCommandStatus.Succeeded, result.Status);
        Assert.NotNull(address);
        Assert.Equal("Planta Silao", address.Name);
        Assert.Null(address.ExteriorNumber);
        Assert.Equal("Silao", address.Municipality);
    }

    [Fact]
    public async Task Create_InvalidPostalCode_ReturnsInvalidPostalCode()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerAddresses customerAddresses = new CustomerAddresses(context, new FixedCurrentTenant(TenantA));
        AddressCommandResult result = await customerAddresses.CreateAsync(customer.Id, new AddressInput("Planta Silao", "361", null, null, null, null, null, null), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.InvalidPostalCode, result.Status);
        Assert.Null(result.Address);
    }

    [Fact]
    public async Task Update_ValidInput_ChangesTheAddress()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        CustomerAddress address = await CustomerDatabase.SeedAddressAsync(options, TenantA, customer.Id, "Planta Silao");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerAddresses customerAddresses = new CustomerAddresses(context, new FixedCurrentTenant(TenantA));
        AddressCommandResult result = await customerAddresses.UpdateAsync(customer.Id, address.Id, new AddressInput("Planta Silao Norte", "36110", null, null, null, null, "Silao", "Guanajuato"), CancellationToken.None);
        AddressSummary? updated = result.Address;
        Assert.Equal(CustomerCommandStatus.Succeeded, result.Status);
        Assert.NotNull(updated);
        Assert.Equal("Planta Silao Norte", updated.Name);
        Assert.Equal("36110", updated.PostalCode);
    }

    [Fact]
    public async Task Deactivate_InactiveAddress_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        CustomerAddress address = await CustomerDatabase.SeedAddressAsync(options, TenantA, customer.Id, "Planta Silao");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerAddresses customerAddresses = new CustomerAddresses(context, new FixedCurrentTenant(TenantA));
        CustomerCommandStatus first = await customerAddresses.DeactivateAsync(customer.Id, address.Id, CancellationToken.None);
        CustomerCommandStatus second = await customerAddresses.DeactivateAsync(customer.Id, address.Id, CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.Succeeded, first);
        Assert.Equal(CustomerCommandStatus.NotFound, second);
    }
}
