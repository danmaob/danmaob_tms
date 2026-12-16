using System;
using System.Threading.Tasks;
using DanmaobTms.Application.Customers;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Customers;

public static class CustomerDatabase
{
    public static async Task<Customer> SeedCustomerAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, string rfc, string legalName)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        Customer customer = new Customer(tenantId, rfc, legalName, "601", "37000", "G03", null, null, 20);
        context.Set<Customer>().Add(customer);
        await context.SaveChangesAsync();
        return customer;
    }

    public static async Task DeactivateCustomerAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, Guid customerId)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        Customer customer = await context.Set<Customer>().SingleAsync(candidate => candidate.Id == customerId);
        customer.Deactivate();
        await context.SaveChangesAsync();
    }

    public static async Task SeedPolicyAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, int defaultCreditDays)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        context.Set<CreditPolicy>().Add(new CreditPolicy(tenantId, defaultCreditDays));
        await context.SaveChangesAsync();
    }

    public static async Task<CustomerContact> SeedContactAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, Guid customerId, string name)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        CustomerContact contact = new CustomerContact(tenantId, customerId, name, null, null, false);
        context.Set<CustomerContact>().Add(contact);
        await context.SaveChangesAsync();
        return contact;
    }

    public static async Task<CustomerAddress> SeedAddressAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, Guid customerId, string name)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        CustomerAddress address = new CustomerAddress(tenantId, customerId, name, "36100", null, null, null, null, null, null);
        context.Set<CustomerAddress>().Add(address);
        await context.SaveChangesAsync();
        return address;
    }

    public static CustomerInput CreateInput(string rfc, string legalName, int? creditDays)
    {
        return new CustomerInput(rfc, legalName, "601", "37000", "G03", null, null, creditDays);
    }
}
