using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Customers;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Customers;

public sealed class CreditPolicyManagement : ICreditPolicyManagement
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public CreditPolicyManagement(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<CreditPolicySettings> GetAsync(CancellationToken cancellationToken)
    {
        int defaultCreditDays = await CustomerQueries.FindDefaultCreditDaysAsync(_context, cancellationToken);
        return new CreditPolicySettings(defaultCreditDays);
    }

    public async Task<CustomerCommandStatus> UpdateAsync(int defaultCreditDays, CancellationToken cancellationToken)
    {
        if (CustomerRules.IsValidCreditDays(defaultCreditDays) == false)
        {
            return CustomerCommandStatus.InvalidCreditDays;
        }

        CreditPolicy? policy = await _context.Set<CreditPolicy>().SingleOrDefaultAsync(cancellationToken);

        if (policy is null)
        {
            _context.Set<CreditPolicy>().Add(new CreditPolicy(_currentTenant.TenantId, defaultCreditDays));
        }

        if (policy is not null)
        {
            policy.ChangeDefaultCreditDays(defaultCreditDays);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return CustomerCommandStatus.Succeeded;
    }
}
