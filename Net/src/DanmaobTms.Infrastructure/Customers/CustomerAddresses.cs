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

public sealed class CustomerAddresses : ICustomerAddresses
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public CustomerAddresses(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<IReadOnlyList<AddressSummary>?> ListAsync(Guid customerId, CancellationToken cancellationToken)
    {
        if (await CustomerQueries.ExistsAsync(_context, customerId, cancellationToken) == false)
        {
            return null;
        }

        List<CustomerAddress> addresses = await _context.Set<CustomerAddress>().AsNoTracking().Where(candidate => candidate.CustomerId == customerId && candidate.IsActive).OrderBy(candidate => candidate.Name).ThenBy(candidate => candidate.Id).ToListAsync(cancellationToken);

        return addresses.Select(CustomerQueries.ToAddress).ToList();
    }

    public async Task<AddressCommandResult> CreateAsync(Guid customerId, AddressInput input, CancellationToken cancellationToken)
    {
        AddressInput normalized = AddressInputRules.Normalize(input);

        CustomerCommandStatus? failure = AddressInputRules.Validate(normalized);

        if (failure is not null)
        {
            return new AddressCommandResult(failure.Value, null);
        }

        if (await CustomerQueries.ExistsAsync(_context, customerId, cancellationToken) == false)
        {
            return new AddressCommandResult(CustomerCommandStatus.NotFound, null);
        }

        CustomerAddress address = new CustomerAddress(_currentTenant.TenantId, customerId, normalized.Name, normalized.PostalCode, normalized.Street, normalized.ExteriorNumber, normalized.InteriorNumber, normalized.Neighborhood, normalized.Municipality, normalized.State);

        _context.Set<CustomerAddress>().Add(address);

        await _context.SaveChangesAsync(cancellationToken);

        return new AddressCommandResult(CustomerCommandStatus.Succeeded, CustomerQueries.ToAddress(address));
    }

    public async Task<AddressCommandResult> UpdateAsync(Guid customerId, Guid addressId, AddressInput input, CancellationToken cancellationToken)
    {
        AddressInput normalized = AddressInputRules.Normalize(input);

        CustomerCommandStatus? failure = AddressInputRules.Validate(normalized);

        if (failure is not null)
        {
            return new AddressCommandResult(failure.Value, null);
        }

        CustomerAddress? address = await FindAsync(customerId, addressId, cancellationToken);

        if (address is null)
        {
            return new AddressCommandResult(CustomerCommandStatus.NotFound, null);
        }

        address.Update(normalized.Name, normalized.PostalCode, normalized.Street, normalized.ExteriorNumber, normalized.InteriorNumber, normalized.Neighborhood, normalized.Municipality, normalized.State);

        await _context.SaveChangesAsync(cancellationToken);

        return new AddressCommandResult(CustomerCommandStatus.Succeeded, CustomerQueries.ToAddress(address));
    }

    public async Task<CustomerCommandStatus> DeactivateAsync(Guid customerId, Guid addressId, CancellationToken cancellationToken)
    {
        CustomerAddress? address = await FindAsync(customerId, addressId, cancellationToken);

        if (address is null)
        {
            return CustomerCommandStatus.NotFound;
        }

        address.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return CustomerCommandStatus.Succeeded;
    }

    private async Task<CustomerAddress?> FindAsync(Guid customerId, Guid addressId, CancellationToken cancellationToken)
    {
        return await _context.Set<CustomerAddress>().SingleOrDefaultAsync(candidate => candidate.Id == addressId && candidate.CustomerId == customerId && candidate.IsActive, cancellationToken);
    }
}
