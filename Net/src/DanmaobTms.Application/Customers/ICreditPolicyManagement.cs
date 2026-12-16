using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Customers;

public interface ICreditPolicyManagement
{
    public Task<CreditPolicySettings> GetAsync(CancellationToken cancellationToken);

    public Task<CustomerCommandStatus> UpdateAsync(int defaultCreditDays, CancellationToken cancellationToken);
}
