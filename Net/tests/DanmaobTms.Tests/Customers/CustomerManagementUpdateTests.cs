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

public sealed class CustomerManagementUpdateTests
{
    private static readonly Guid TenantA = Guid.Parse("0c1d2e3f-4a5b-4c6d-9e7f-9a0b1c2d3e4f");
    private static readonly Guid TenantB = Guid.Parse("1d2e3f4a-5b6c-4d7e-8f8a-0b1c2d3e4f5a");

    [Fact]
    public async Task Update_InputWithoutCreditDays_ChangesTheCustomerAndKeepsItsCreditDays()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Transportes del Bajio");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.UpdateAsync(customer.Id, CustomerDatabase.CreateInput("ABC010101AB1", "Transportes del Centro", null), CancellationToken.None);
        CustomerSummary? updated = result.Customer;
        Assert.Equal(CustomerCommandStatus.Succeeded, result.Status);
        Assert.NotNull(updated);
        Assert.Equal("Transportes del Centro", updated.LegalName);
        Assert.Equal(20, updated.CreditDays);
    }

    [Fact]
    public async Task Update_GivenCreditDays_ChangesThem()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Transportes del Bajio");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        await customerManagement.UpdateAsync(customer.Id, CustomerDatabase.CreateInput("ABC010101AB1", "Transportes del Bajio", 60), CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Customer stored = await readContext.Set<Customer>().SingleAsync(candidate => candidate.Id == customer.Id);
        Assert.Equal(60, stored.CreditDays);
    }

    [Fact]
    public async Task Update_CustomerOfAnotherCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantB, "ABC010101AB1", "Transportes del Bajio");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.UpdateAsync(customer.Id, CustomerDatabase.CreateInput("ABC010101AB1", "Transportes del Centro", null), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task Update_RfcOfAnotherActiveCustomer_ReturnsRfcTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Transportes del Bajio");
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "DEF020202CD2", "Fletes del Norte");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.UpdateAsync(customer.Id, CustomerDatabase.CreateInput("ABC010101AB1", "Fletes del Norte", null), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.RfcTaken, result.Status);
    }

    [Fact]
    public async Task Update_InvalidTaxRegime_ReturnsInvalidTaxRegime()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Transportes del Bajio");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.UpdateAsync(customer.Id, new CustomerInput("ABC010101AB1", "Transportes del Bajio", "60", "37000", null, null, null, null), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.InvalidTaxRegime, result.Status);
        Assert.Null(result.Customer);
    }
}
