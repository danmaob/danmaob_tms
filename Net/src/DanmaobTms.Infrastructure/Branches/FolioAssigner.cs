using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Branches;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DanmaobTms.Infrastructure.Branches;

public sealed class FolioAssigner : IFolioAssigner
{
    public const int MaxAttempts = 3;
    private readonly TmsDbContext _context;

    public FolioAssigner(TmsDbContext context)
    {
        _context = context;
    }

    public async Task<FolioResult?> TakeAsync(Guid branchId, DocumentType documentType, CancellationToken cancellationToken)
    {
        for (int attempt = 1; attempt < MaxAttempts; attempt++)
        {
            try
            {
                return await TakeOnceAsync(branchId, documentType, cancellationToken);
            }
            catch (DbUpdateConcurrencyException exception)
            {
                await ReloadAsync(exception, cancellationToken);
            }
        }

        return await TakeOnceAsync(branchId, documentType, cancellationToken);
    }

    private async Task<FolioResult?> TakeOnceAsync(Guid branchId, DocumentType documentType, CancellationToken cancellationToken)
    {
        bool branchIsActive = await _context.Set<Branch>().AnyAsync(candidate => candidate.Id == branchId && candidate.IsActive, cancellationToken);
        if (branchIsActive == false)
        {
            return null;
        }
        DocumentSeries? documentSeries = await _context.Set<DocumentSeries>().SingleOrDefaultAsync(candidate => candidate.BranchId == branchId && candidate.DocumentType == documentType, cancellationToken);
        if (documentSeries is null)
        {
            return null;
        }
        long folio = documentSeries.TakeFolio();
        await _context.SaveChangesAsync(cancellationToken);
        return new FolioResult(documentSeries.Series, folio);
    }

    private static async Task ReloadAsync(DbUpdateConcurrencyException exception, CancellationToken cancellationToken)
    {
        foreach (EntityEntry entry in exception.Entries)
        {
            await entry.ReloadAsync(cancellationToken);
        }
    }
}
