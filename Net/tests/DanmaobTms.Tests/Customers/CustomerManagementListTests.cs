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

public sealed class CustomerManagementListTests
{
    private static readonly Guid TenantA = Guid.Parse("2e3f4a5b-6c7d-4e8f-9a9b-1c2d3e4f5a6b");
    private static readonly Guid TenantB = Guid.Parse("3f4a5b6c-7d8e-4f9a-8b0c-2d3e4f5a6b7c");

    [Fact]
    public async Task List_DefaultFilters_ReturnsOnlyActiveCustomersByLegalName()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "DEF020202CD2", "Zeta Logistica");
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        Customer inactive = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "GHI030303EF3", "Beta Fletes");
        await CustomerDatabase.DeactivateCustomerAsync(options, TenantA, inactive.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerListResult result = await customerManagement.ListAsync(null, false, 1, 100, CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.Succeeded, result.Status);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.Equal("Alfa Transportes", result.Page.Items[0].LegalName);
        Assert.Equal("Zeta Logistica", result.Page.Items[1].LegalName);
    }

    [Fact]
    public async Task List_IncludeInactive_ReturnsEveryCustomer()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        Customer inactive = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "GHI030303EF3", "Beta Fletes");
        await CustomerDatabase.DeactivateCustomerAsync(options, TenantA, inactive.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerListResult result = await customerManagement.ListAsync(null, true, 1, 100, CancellationToken.None);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.False(result.Page.Items[1].IsActive);
    }

    [Fact]
    public async Task List_Search_MatchesTheLegalNameOrTheRfc()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "DEF020202CD2", "Zeta Logistica");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerListResult byLegalName = await customerManagement.ListAsync(" Zeta ", false, 1, 100, CancellationToken.None);
        CustomerListResult byRfc = await customerManagement.ListAsync("abc0101", false, 1, 100, CancellationToken.None);
        CustomerSummary legalNameMatch = Assert.Single(byLegalName.Page.Items);
        CustomerSummary rfcMatch = Assert.Single(byRfc.Page.Items);
        Assert.Equal("DEF020202CD2", legalNameMatch.Rfc);
        Assert.Equal("Alfa Transportes", rfcMatch.LegalName);
    }

    [Fact]
    public async Task List_SecondPage_ReturnsTheRemainingCustomers()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "GHI030303EF3", "Beta Fletes");
        await CustomerDatabase.SeedCustomerAsync(options, TenantA, "DEF020202CD2", "Zeta Logistica");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerListResult result = await customerManagement.ListAsync(null, false, 2, 2, CancellationToken.None);
        CustomerSummary remaining = Assert.Single(result.Page.Items);
        Assert.Equal(2, result.Page.Page);
        Assert.Equal(3, result.Page.TotalCount);
        Assert.Equal("Zeta Logistica", remaining.LegalName);
    }

    [Fact]
    public async Task List_PageSizeAboveTheLimit_ReturnsInvalidPage()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerListResult result = await customerManagement.ListAsync(null, false, 1, 501, CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.InvalidPage, result.Status);
        Assert.Empty(result.Page.Items);
    }

    [Fact]
    public async Task List_CustomerOfAnotherCompany_IsNotListed()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedCustomerAsync(options, TenantB, "ABC010101AB1", "Alfa Transportes");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerManagement customerManagement = new CustomerManagement(context, new FixedCurrentTenant(TenantA));
        CustomerListResult result = await customerManagement.ListAsync(null, true, 1, 100, CancellationToken.None);
        Assert.Equal(0, result.Page.TotalCount);
        Assert.Empty(result.Page.Items);
    }
}
