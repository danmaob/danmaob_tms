using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Customers;

public interface ICustomerAddresses
{
    public Task<IReadOnlyList<AddressSummary>?> ListAsync(Guid customerId, CancellationToken cancellationToken);

    public Task<AddressCommandResult> CreateAsync(Guid customerId, AddressInput input, CancellationToken cancellationToken);

    public Task<AddressCommandResult> UpdateAsync(Guid customerId, Guid addressId, AddressInput input, CancellationToken cancellationToken);

    public Task<CustomerCommandStatus> DeactivateAsync(Guid customerId, Guid addressId, CancellationToken cancellationToken);
}
