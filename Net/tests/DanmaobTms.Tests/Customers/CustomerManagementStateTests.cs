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

public sealed class CustomerManagementStateTests
{
    private static readonly Guid TenantA = Guid.Parse("4a5b6c7d-8e9f-4a0b-9c1d-3e4f5a6b7c8d");
    private static readonly Guid TenantB = Guid.Parse("5b6c7d8e-9f0a-4b1c-8d2e-4f5a6b7c8d9e");

    [Fact]
    public async Task Get_CustomerOfTheCompany_ReturnsIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerSummary? found = await customerManagement.GetAsync(customer.Id, CancellationToken.None);
        Assert.NotNull(found);
        Assert.Equal("Alfa Transportes", found.LegalName);
        Assert.Equal(20, found.CreditDays);
    }

    [Fact]
    public async Task Get_CustomerOfAnotherCompany_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantB, "ABC010101AB1", "Alfa Transportes");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerSummary? found = await customerManagement.GetAsync(customer.Id, CancellationToken.None);
        Assert.Null(found);
    }

    [Fact]
    public async Task Deactivate_ActiveCustomer_KeepsItInactive()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.DeactivateAsync(customer.Id, CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.Succeeded, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Customer stored = await readContext.Set<Customer>().SingleAsync(candidate => candidate.Id == customer.Id);
        Assert.False(stored.IsActive);
    }

    [Fact]
    public async Task Deactivate_UnknownCustomer_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.DeactivateAsync(Guid.NewGuid(), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.NotFound, result.Status);
        Assert.Null(result.Customer);
    }

    [Fact]
    public async Task Reactivate_InactiveCustomer_ActivatesIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        await CustomerDatabase.DeactivateCustomerAsync(options, TenantA, customer.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.ReactivateAsync(customer.Id, CancellationToken.None);
        CustomerSummary? reactivated = result.Customer;
        Assert.Equal(CustomerCommandStatus.Succeeded, result.Status);
        Assert.NotNull(reactivated);
        Assert.True(reactivated.IsActive);
    }

    [Fact]
    public async Task Reactivate_RfcTakenByAnotherActiveCustomer_ReturnsRfcTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer previous = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        await CustomerDatabase.DeactivateCustomerAsync(options, TenantA, previous.Id);
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes Nueva");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandResult result = await customerManagement.ReactivateAsync(previous.Id, CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.RfcTaken, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Customer stored = await readContext.Set<Customer>().SingleAsync(candidate => candidate.Id == previous.Id);
        Assert.False(stored.IsActive);
    }
}
