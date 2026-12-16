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

public sealed class CustomerContactsTests
{
    private static readonly Guid TenantA = Guid.Parse("7d8e9f0a-1b2c-4d3e-8f4a-6b7c8d9e0f1a");
    private static readonly Guid TenantB = Guid.Parse("8e9f0a1b-2c3d-4e4f-9a5b-7c8d9e0f1a2b");

    [Fact]
    public async Task List_CustomerWithContacts_ReturnsThemByName()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        await CustomerDatabase.SeedContactAsync(options, TenantA, customer.Id, "Zoila Ruiz");
        await CustomerDatabase.SeedContactAsync(options, TenantA, customer.Id, "Ana Diaz");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerContacts customerContacts = new CustomerContacts(context, new FixedCurrentTenant(TenantA));
        IReadOnlyList<ContactSummary>? contacts = await customerContacts.ListAsync(customer.Id, CancellationToken.None);
        Assert.NotNull(contacts);
        Assert.Equal(2, contacts.Count);
        Assert.Equal("Ana Diaz", contacts[0].Name);
    }

    [Fact]
    public async Task List_UnknownCustomer_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerContacts customerContacts = new CustomerContacts(context, new FixedCurrentTenant(TenantA));
        IReadOnlyList<ContactSummary>? contacts = await customerContacts.ListAsync(Guid.NewGuid(), CancellationToken.None);
        Assert.Null(contacts);
    }

    [Fact]
    public async Task Create_ValidInput_SavesTheNormalizedContact()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerContacts customerContacts = new CustomerContacts(context, new FixedCurrentTenant(TenantA));
        ContactCommandResult result = await customerContacts.CreateAsync(customer.Id, new ContactInput(" Maria Lopez ", "Cobranza@Cliente.mx", null, true), CancellationToken.None);
        ContactSummary? contact = result.Contact;
        Assert.Equal(CustomerCommandStatus.Succeeded, result.Status);
        Assert.NotNull(contact);
        Assert.Equal("Maria Lopez", contact.Name);
        Assert.Equal("cobranza@cliente.mx", contact.Email);
        Assert.True(contact.IsBilling);
    }

    [Fact]
    public async Task Create_CustomerOfAnotherCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantB, "ABC010101AB1", "Alfa Transportes");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerContacts customerContacts = new CustomerContacts(context, new FixedCurrentTenant(TenantA));
        ContactCommandResult result = await customerContacts.CreateAsync(customer.Id, new ContactInput("Maria Lopez", null, null, false), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.NotFound, result.Status);
        Assert.Null(result.Contact);
    }

    [Fact]
    public async Task Create_InvalidEmail_ReturnsInvalidEmail()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerContacts customerContacts = new CustomerContacts(context, new FixedCurrentTenant(TenantA));
        ContactCommandResult result = await customerContacts.CreateAsync(customer.Id, new ContactInput("Maria Lopez", "cobranza", null, false), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.InvalidEmail, result.Status);
    }

    [Fact]
    public async Task Update_ContactOfAnotherCustomer_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer owner = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        Customer other = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "DEF020202CD2", "Zeta Logistica");
        CustomerContact contact = await CustomerDatabase.SeedContactAsync(options, TenantA, owner.Id, "Ana Diaz");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerContacts customerContacts = new CustomerContacts(context, new FixedCurrentTenant(TenantA));
        ContactCommandResult result = await customerContacts.UpdateAsync(other.Id, contact.Id, new ContactInput("Ana Diaz", null, null, true), CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task Delete_Contact_RemovesIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, TenantA, "ABC010101AB1", "Alfa Transportes");
        CustomerContact contact = await CustomerDatabase.SeedContactAsync(options, TenantA, customer.Id, "Ana Diaz");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CustomerContacts customerContacts = new CustomerContacts(context, new FixedCurrentTenant(TenantA));
        CustomerCommandStatus status = await customerContacts.DeleteAsync(customer.Id, contact.Id, CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.Succeeded, status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int contactCount = await readContext.Set<CustomerContact>().CountAsync();
        Assert.Equal(0, contactCount);
    }
}
