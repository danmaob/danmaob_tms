using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Customers;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Customers;

public sealed class CustomerContacts : ICustomerContacts
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public CustomerContacts(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<IReadOnlyList<ContactSummary>?> ListAsync(Guid customerId, CancellationToken cancellationToken)
    {
        if (await CustomerQueries.ExistsAsync(_context, customerId, cancellationToken) == false)
        {
            return null;
        }

        List<CustomerContact> contacts = await _context.Set<CustomerContact>().AsNoTracking().Where(candidate => candidate.CustomerId == customerId).OrderBy(candidate => candidate.Name).ThenBy(candidate => candidate.Id).ToListAsync(cancellationToken);

        return contacts.Select(CustomerQueries.ToContact).ToList();
    }

    public async Task<ContactCommandResult> CreateAsync(Guid customerId, ContactInput input, CancellationToken cancellationToken)
    {
        ContactInput normalized = ContactInputRules.Normalize(input);

        CustomerCommandStatus? failure = ContactInputRules.Validate(normalized);

        if (failure is not null)
        {
            return new ContactCommandResult(failure.Value, null);
        }

        if (await CustomerQueries.ExistsAsync(_context, customerId, cancellationToken) == false)
        {
            return new ContactCommandResult(CustomerCommandStatus.NotFound, null);
        }

        CustomerContact contact = new CustomerContact(_currentTenant.TenantId, customerId, normalized.Name, normalized.Email, normalized.Phone, normalized.IsBilling);

        _context.Set<CustomerContact>().Add(contact);

        await _context.SaveChangesAsync(cancellationToken);

        return new ContactCommandResult(CustomerCommandStatus.Succeeded, CustomerQueries.ToContact(contact));
    }

    public async Task<ContactCommandResult> UpdateAsync(Guid customerId, Guid contactId, ContactInput input, CancellationToken cancellationToken)
    {
        ContactInput normalized = ContactInputRules.Normalize(input);

        CustomerCommandStatus? failure = ContactInputRules.Validate(normalized);

        if (failure is not null)
        {
            return new ContactCommandResult(failure.Value, null);
        }

        CustomerContact? contact = await FindAsync(customerId, contactId, cancellationToken);

        if (contact is null)
        {
            return new ContactCommandResult(CustomerCommandStatus.NotFound, null);
        }

        contact.Update(normalized.Name, normalized.Email, normalized.Phone, normalized.IsBilling);

        await _context.SaveChangesAsync(cancellationToken);

        return new ContactCommandResult(CustomerCommandStatus.Succeeded, CustomerQueries.ToContact(contact));
    }

    public async Task<CustomerCommandStatus> DeleteAsync(Guid customerId, Guid contactId, CancellationToken cancellationToken)
    {
        CustomerContact? contact = await FindAsync(customerId, contactId, cancellationToken);

        if (contact is null)
        {
            return CustomerCommandStatus.NotFound;
        }

        _context.Set<CustomerContact>().Remove(contact);

        await _context.SaveChangesAsync(cancellationToken);

        return CustomerCommandStatus.Succeeded;
    }

    private async Task<CustomerContact?> FindAsync(Guid customerId, Guid contactId, CancellationToken cancellationToken)
    {
        return await _context.Set<CustomerContact>().SingleOrDefaultAsync(candidate => candidate.Id == contactId && candidate.CustomerId == customerId, cancellationToken);
    }
}
