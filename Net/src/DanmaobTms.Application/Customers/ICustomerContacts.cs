using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Customers;

public interface ICustomerContacts
{
    public Task<IReadOnlyList<ContactSummary>?> ListAsync(Guid customerId, CancellationToken cancellationToken);

    public Task<ContactCommandResult> CreateAsync(Guid customerId, ContactInput input, CancellationToken cancellationToken);

    public Task<ContactCommandResult> UpdateAsync(Guid customerId, Guid contactId, ContactInput input, CancellationToken cancellationToken);

    public Task<CustomerCommandStatus> DeleteAsync(Guid customerId, Guid contactId, CancellationToken cancellationToken);
}
