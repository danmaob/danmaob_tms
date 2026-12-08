using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Platform;

public sealed class PlatformSessionStatus : IPlatformSessionStatus
{
    private readonly TmsDbContext _context;

    public PlatformSessionStatus(TmsDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsActiveAsync(Guid platformAdminId, CancellationToken cancellationToken)
    {
        return await _context.Set<PlatformAdmin>().AnyAsync(admin => admin.Id == platformAdminId && admin.IsActive, cancellationToken);
    }
}
