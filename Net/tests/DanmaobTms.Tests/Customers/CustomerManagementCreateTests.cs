using System;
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

public sealed class CustomerManagementCreateTests
{
    private static readonly Guid TenantA = Guid.Parse("8a9b0c1d-2e3f-4a4b-9c5d-7e8f9a0b1c2d");
    private static readonly Guid TenantB = Guid.Parse("9b0c1d2e-3f4a-4b5c-8d6e-8f9a0b1c2d3e");

    [Fact]
    public async Task Create_ValidInputWithoutCreditDays_UsesThirtyDays()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.CreateAsync(CustomerDatabase.CreateInput(" abc010101ab1 ", "Transportes del Bajio", null), CancellationToken.None);
        CustomerSummary? customer = result.Customer;
        Assert.Equal(CustomerCommandStatus.Succeeded, result.Status);
        Assert.NotNull(customer);
        Assert.Equal("ABC010101AB1", customer.Rfc);
        Assert.Equal(30, customer.CreditDays);
        Assert.True(customer.IsActive);
    }

    [Fact]
    public async Task Create_CompanyWithItsOwnPolicy_UsesItsDefaultCreditDays()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedPolicyAsync(options, TenantA, 45);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.CreateAsync(CustomerDatabase.CreateInput("ABC010101AB1", "Transportes del Bajio", null), CancellationToken.None);
        CustomerSummary? customer = result.Customer;
        Assert.NotNull(customer);
        Assert.Equal(45, customer.CreditDays);
    }

    [Fact]
    public async Task Create_GivenCreditDays_KeepsThem()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedPolicyAsync(options, TenantA, 45);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.CreateAsync(CustomerDatabase.CreateInput("ABC010101AB1", "Transportes del Bajio", 0), CancellationToken.None);
        CustomerSummary? customer = result.Customer;
        Assert.NotNull(customer);
        Assert.Equal(0, customer.CreditDays);
    }

    [Fact]
    public async Task Create_RfcOfAnActiveCustomer_ReturnsRfcTakenAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Transportes del Bajio");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.CreateAsync(CustomerDatabase.CreateInput("ABC010101AB1", "Otro Nombre", null), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.RfcTaken, result.Status);
        Assert.Null(result.Customer);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int customerCount = await readContext.Set<Customer>().CountAsync();
        Assert.Equal(1, customerCount);
    }

    [Fact]
    public async Task Create_RfcOfAnInactiveCustomer_SavesTheCustomer()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer previous = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Transportes del Bajio");
        await CustomerDatabase.DeactivateCustomerAsync(options, TenantA, previous.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.CreateAsync(CustomerDatabase.CreateInput("ABC010101AB1", "Transportes del Bajio", null), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task Create_RfcOfACustomerOfAnotherCompany_SavesTheCustomer()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedCustomerAsync(options, TenantB, "ABC010101AB1", "Transportes del Bajio");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.CreateAsync(CustomerDatabase.CreateInput("ABC010101AB1", "Transportes del Bajio", null), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task Create_GenericForeignRfcTwice_SavesBothCustomers()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult first = await customerManagement.CreateAsync(new CustomerInput("XEXX010101000", "Freight Lines Inc", "616", "37000", "S01", "USA", "123456789", null), CancellationToken.None);
        CustomerCommandResult second = await customerManagement.CreateAsync(new CustomerInput("XEXX010101000", "Cargo Express LLC", "616", "37000", "S01", "CAN", "987654321", null), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.Succeeded, first.Status);
        Assert.Equal(CustomerCommandStatus.Succeeded, second.Status);
    }

    [Fact]
    public async Task Create_ForeignCustomerFromMexico_ReturnsInvalidForeignDataAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.CreateAsync(new CustomerInput("XEXX010101000", "Freight Lines Inc", "616", "37000", "S01", "MEX", "123456789", null), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.InvalidForeignData, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int customerCount = await readContext.Set<Customer>().CountAsync();
        Assert.Equal(0, customerCount);
    }
}
