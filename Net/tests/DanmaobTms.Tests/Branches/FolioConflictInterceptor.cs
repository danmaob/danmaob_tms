using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DanmaobTms.Tests.Branches;

public sealed class FolioConflictInterceptor : SaveChangesInterceptor
{
    private readonly DbContextOptions<TmsDbContext> _plainOptions;
    private readonly Guid _tenantId;
    private readonly int _maxConflicts;

    public FolioConflictInterceptor(DbContextOptions<TmsDbContext> plainOptions, Guid tenantId, int maxConflicts)
    {
        _plainOptions = plainOptions;
        _tenantId = tenantId;
        _maxConflicts = maxConflicts;
    }

    public int Conflicts { get; private set; }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (Conflicts < _maxConflicts)
        {
            Conflicts++;
            using TmsDbContext otherContext = RoleDatabase.CreateContext(_plainOptions, _tenantId);
            DocumentSeries documentSeries = await otherContext.Set<DocumentSeries>().SingleAsync(candidate => candidate.DocumentType == DocumentType.Trip, cancellationToken);
            documentSeries.TakeFolio();
            await otherContext.SaveChangesAsync(cancellationToken);
        }

        return result;
    }
}
