using System;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Customers;

public interface ICustomerManagement
{
    public Task<CustomerListResult> ListAsync(string? search, bool includeInactive, int page, int pageSize, CancellationToken cancellationToken);

    public Task<CustomerSummary?> GetAsync(Guid customerId, CancellationToken cancellationToken);

    public Task<CustomerCommandResult> CreateAsync(CustomerInput input, CancellationToken cancellationToken);

    public Task<CustomerCommandResult> UpdateAsync(Guid customerId, CustomerInput input, CancellationToken cancellationToken);

    public Task<CustomerCommandResult> DeactivateAsync(Guid customerId, CancellationToken cancellationToken);

    public Task<CustomerCommandResult> ReactivateAsync(Guid customerId, CancellationToken cancellationToken);
}
