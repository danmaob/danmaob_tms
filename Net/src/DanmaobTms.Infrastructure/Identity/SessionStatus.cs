using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Identity;

public sealed class SessionStatus : ISessionStatus
{
    private readonly TmsDbContext _context;

    public SessionStatus(TmsDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsSessionActiveAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken)
    {
        User? user = await _context.Set<User>().AsNoTracking().SingleOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken);
        if (user is null)
        {
            return false;
        }
        if (user.IsActive == false)
        {
            return false;
        }
        Guid customerAccountId = user.CustomerAccountId;
        bool accountActive = await _context.Set<CustomerAccount>().AnyAsync(account => account.Id == customerAccountId && account.IsActive, cancellationToken);
        if (accountActive == false)
        {
            return false;
        }
        bool tenantActive = await _context.Set<Tenant>().AnyAsync(tenant => tenant.Id == tenantId && tenant.CustomerAccountId == customerAccountId && tenant.IsActive, cancellationToken);
        if (tenantActive == false)
        {
            return false;
        }
        return await _context.Set<TenantMembership>().IgnoreQueryFilters().AnyAsync(membership => membership.UserId == userId && membership.TenantId == tenantId && membership.IsActive, cancellationToken);
    }
}
