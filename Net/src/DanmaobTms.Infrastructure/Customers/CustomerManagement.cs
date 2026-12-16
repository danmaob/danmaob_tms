using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Customers;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Infrastructure.Auditing;
using DanmaobTms.Infrastructure.Branches;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Customers;

public sealed class CustomerManagement : ICustomerManagement
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public CustomerManagement(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<CustomerListResult> ListAsync(string? search, bool includeInactive, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (AuditQueryRules.IsValidPage(page, pageSize) == false)
        {
            return new CustomerListResult(CustomerCommandStatus.InvalidPage, new CustomerPage(page, pageSize, 0, []));
        }

        IQueryable<Customer> query = _context.Set<Customer>().AsNoTracking();

        if (includeInactive == false)
        {
            query = query.Where(candidate => candidate.IsActive);
        }

        if (BranchInputRules.Clean(search) is string text)
        {
            query = CustomerQueries.Search(query, text);
        }

        int totalCount = await query.CountAsync(cancellationToken);

        List<Customer> customers = await query.OrderBy(candidate => candidate.LegalName).ThenBy(candidate => candidate.Id).Skip(AuditQueryRules.SkipCount(page, pageSize)).Take(pageSize).ToListAsync(cancellationToken);

        List<CustomerSummary> items = customers.Select(CustomerQueries.ToSummary).ToList();

        return new CustomerListResult(CustomerCommandStatus.Succeeded, new CustomerPage(page, pageSize, totalCount, items));
    }

    public async Task<CustomerSummary?> GetAsync(Guid customerId, CancellationToken cancellationToken)
    {
        Customer? customer = await FindAsync(customerId, cancellationToken);

        if (customer is null)
        {
            return null;
        }

        return CustomerQueries.ToSummary(customer);
    }

    public async Task<CustomerCommandResult> CreateAsync(CustomerInput input, CancellationToken cancellationToken)
    {
        CustomerInput normalized = CustomerInputRules.Normalize(input);

        CustomerCommandStatus? failure = CustomerInputRules.Validate(normalized);

        if (failure is not null)
        {
            return new CustomerCommandResult(failure.Value, null);
        }

        if (await CustomerQueries.IsRfcTakenAsync(_context, normalized.Rfc, Guid.Empty, cancellationToken))
        {
            return new CustomerCommandResult(CustomerCommandStatus.RfcTaken, null);
        }

        int creditDays = normalized.CreditDays ?? await CustomerQueries.FindDefaultCreditDaysAsync(_context, cancellationToken);

        Customer customer = new Customer(_currentTenant.TenantId, normalized.Rfc, normalized.LegalName, normalized.TaxRegime, normalized.FiscalPostalCode, normalized.CfdiUse, normalized.TaxResidence, normalized.ForeignTaxId, creditDays);

        _context.Set<Customer>().Add(customer);

        await _context.SaveChangesAsync(cancellationToken);

        return new CustomerCommandResult(CustomerCommandStatus.Succeeded, CustomerQueries.ToSummary(customer));
    }

    public async Task<CustomerCommandResult> UpdateAsync(Guid customerId, CustomerInput input, CancellationToken cancellationToken)
    {
        CustomerInput normalized = CustomerInputRules.Normalize(input);

        CustomerCommandStatus? failure = CustomerInputRules.Validate(normalized);

        if (failure is not null)
        {
            return new CustomerCommandResult(failure.Value, null);
        }

        Customer? customer = await FindAsync(customerId, cancellationToken);

        if (customer is null)
        {
            return new CustomerCommandResult(CustomerCommandStatus.NotFound, null);
        }

        if (customer.IsActive && await CustomerQueries.IsRfcTakenAsync(_context, normalized.Rfc, customerId, cancellationToken))
        {
            return new CustomerCommandResult(CustomerCommandStatus.RfcTaken, null);
        }

        customer.Update(normalized.Rfc, normalized.LegalName, normalized.TaxRegime, normalized.FiscalPostalCode, normalized.CfdiUse, normalized.TaxResidence, normalized.ForeignTaxId, normalized.CreditDays ?? customer.CreditDays);

        await _context.SaveChangesAsync(cancellationToken);

        return new CustomerCommandResult(CustomerCommandStatus.Succeeded, CustomerQueries.ToSummary(customer));
    }

    public async Task<CustomerCommandResult> DeactivateAsync(Guid customerId, CancellationToken cancellationToken)
    {
        Customer? customer = await FindAsync(customerId, cancellationToken);

        if (customer is null)
        {
            return new CustomerCommandResult(CustomerCommandStatus.NotFound, null);
        }

        customer.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return new CustomerCommandResult(CustomerCommandStatus.Succeeded, CustomerQueries.ToSummary(customer));
    }

    public async Task<CustomerCommandResult> ReactivateAsync(Guid customerId, CancellationToken cancellationToken)
    {
        Customer? customer = await FindAsync(customerId, cancellationToken);

        if (customer is null)
        {
            return new CustomerCommandResult(CustomerCommandStatus.NotFound, null);
        }

        if (await CustomerQueries.IsRfcTakenAsync(_context, customer.Rfc, customerId, cancellationToken))
        {
            return new CustomerCommandResult(CustomerCommandStatus.RfcTaken, null);
        }

        customer.Reactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return new CustomerCommandResult(CustomerCommandStatus.Succeeded, CustomerQueries.ToSummary(customer));
    }

    private async Task<Customer?> FindAsync(Guid customerId, CancellationToken cancellationToken)
    {
        return await _context.Set<Customer>().SingleOrDefaultAsync(candidate => candidate.Id == customerId, cancellationToken);
    }
}
