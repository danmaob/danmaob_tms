using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Branches;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Branches;

public sealed class BranchManagement : IBranchManagement
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public BranchManagement(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<IReadOnlyList<BranchSummary>> ListAsync(CancellationToken cancellationToken)
    {
        List<Branch> branches = await _context.Set<Branch>().AsNoTracking().Where(candidate => candidate.IsActive).OrderByDescending(candidate => candidate.IsMain).ThenBy(candidate => candidate.Name).ToListAsync(cancellationToken);
        List<DocumentSeries> series = await _context.Set<DocumentSeries>().AsNoTracking().ToListAsync(cancellationToken);
        return branches.Select(branch => BranchQueries.ToSummary(branch, series)).ToList();
    }

    public async Task<BranchCommandResult> CreateAsync(BranchInput input, CancellationToken cancellationToken)
    {
        BranchInput normalized = BranchInputRules.Normalize(input);
        BranchCommandStatus? failure = BranchInputRules.Validate(normalized);
        if (failure is not null)
        {
            return new BranchCommandResult(failure.Value, null);
        }
        if (await BranchQueries.IsNameTakenAsync(_context, normalized.Name, Guid.Empty, cancellationToken))
        {
            return new BranchCommandResult(BranchCommandStatus.NameTaken, null);
        }
        if (await BranchQueries.IsSeriesTakenAsync(_context, normalized, Guid.Empty, cancellationToken))
        {
            return new BranchCommandResult(BranchCommandStatus.SeriesTaken, null);
        }
        Branch branch = new Branch(_currentTenant.TenantId, normalized.Name, false, normalized.PostalCode);
        branch.UpdateAddress(normalized.Street, normalized.ExteriorNumber, normalized.InteriorNumber, normalized.Neighborhood, normalized.Municipality, normalized.State);
        List<DocumentSeries> series = new List<DocumentSeries>();
        _context.Set<Branch>().Add(branch);
        ApplySeries(branch, series, DocumentType.ServiceOrder, normalized.ServiceOrderSeries);
        ApplySeries(branch, series, DocumentType.Trip, normalized.TripSeries);
        ApplySeries(branch, series, DocumentType.Invoice, normalized.InvoiceSeries);
        await _context.SaveChangesAsync(cancellationToken);
        return new BranchCommandResult(BranchCommandStatus.Succeeded, BranchQueries.ToSummary(branch, series));
    }

    public async Task<BranchCommandResult> UpdateAsync(Guid branchId, BranchInput input, CancellationToken cancellationToken)
    {
        BranchInput normalized = BranchInputRules.Normalize(input);
        BranchCommandStatus? failure = BranchInputRules.Validate(normalized);
        if (failure is not null)
        {
            return new BranchCommandResult(failure.Value, null);
        }
        Branch? branch = await _context.Set<Branch>().SingleOrDefaultAsync(candidate => candidate.Id == branchId && candidate.IsActive, cancellationToken);
        if (branch is null)
        {
            return new BranchCommandResult(BranchCommandStatus.NotFound, null);
        }
        if (await BranchQueries.IsNameTakenAsync(_context, normalized.Name, branchId, cancellationToken))
        {
            return new BranchCommandResult(BranchCommandStatus.NameTaken, null);
        }
        if (await BranchQueries.IsSeriesTakenAsync(_context, normalized, branchId, cancellationToken))
        {
            return new BranchCommandResult(BranchCommandStatus.SeriesTaken, null);
        }
        List<DocumentSeries> series = await _context.Set<DocumentSeries>().Where(candidate => candidate.BranchId == branchId).ToListAsync(cancellationToken);
        branch.UpdateDetails(normalized.Name, normalized.PostalCode);
        branch.UpdateAddress(normalized.Street, normalized.ExteriorNumber, normalized.InteriorNumber, normalized.Neighborhood, normalized.Municipality, normalized.State);
        ApplySeries(branch, series, DocumentType.ServiceOrder, normalized.ServiceOrderSeries);
        ApplySeries(branch, series, DocumentType.Trip, normalized.TripSeries);
        ApplySeries(branch, series, DocumentType.Invoice, normalized.InvoiceSeries);
        await _context.SaveChangesAsync(cancellationToken);
        return new BranchCommandResult(BranchCommandStatus.Succeeded, BranchQueries.ToSummary(branch, series));
    }

    public async Task<BranchCommandResult> DeactivateAsync(Guid branchId, CancellationToken cancellationToken)
    {
        Branch? branch = await _context.Set<Branch>().SingleOrDefaultAsync(candidate => candidate.Id == branchId && candidate.IsActive, cancellationToken);
        if (branch is null)
        {
            return new BranchCommandResult(BranchCommandStatus.NotFound, null);
        }
        if (branch.IsMain)
        {
            return new BranchCommandResult(BranchCommandStatus.MainBranch, null);
        }
        branch.Deactivate();
        await _context.SaveChangesAsync(cancellationToken);
        return new BranchCommandResult(BranchCommandStatus.Succeeded, null);
    }

    private void ApplySeries(Branch branch, List<DocumentSeries> series, DocumentType documentType, string text)
    {
        DocumentSeries? existing = series.SingleOrDefault(candidate => candidate.DocumentType == documentType);
        if (existing is null)
        {
            DocumentSeries created = new DocumentSeries(branch, documentType, text);
            _context.Set<DocumentSeries>().Add(created);
            series.Add(created);
            return;
        }
        existing.ChangeSeries(text);
    }
}
