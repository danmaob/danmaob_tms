using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Platform;

public sealed class PlatformAuditLog : IPlatformAuditLog
{
    public const int MaxEntries = 500;

    private readonly TmsDbContext _context;

    public PlatformAuditLog(TmsDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PlatformAuditRecord>> ListAsync(CancellationToken cancellationToken)
    {
        List<PlatformAuditEntry> entries = await _context.Set<PlatformAuditEntry>().AsNoTracking().OrderByDescending(entry => entry.OccurredAt).Take(MaxEntries).ToListAsync(cancellationToken);

        List<PlatformAuditRecord> records = entries.Select(ToRecord).ToList();

        return records;
    }

    private static PlatformAuditRecord ToRecord(PlatformAuditEntry entry)
    {
        return new PlatformAuditRecord(entry.Id, entry.OccurredAt, entry.PlatformAdminId, entry.EntityName, entry.EntityId, entry.Operation.ToString(), entry.OldValues, entry.NewValues);
    }
}
