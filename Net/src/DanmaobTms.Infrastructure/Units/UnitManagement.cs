using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Application.Units;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Auditing;
using DanmaobTms.Infrastructure.Branches;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Units;

public sealed class UnitManagement : IUnitManagement
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public UnitManagement(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<UnitListResult> ListAsync(string? search, bool includeInactive, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (AuditQueryRules.IsValidPage(page, pageSize) == false)
        {
            return new UnitListResult(UnitCommandStatus.InvalidPage, new UnitPage(page, pageSize, 0, []));
        }

        IQueryable<Unit> query = _context.Set<Unit>().AsNoTracking();

        if (includeInactive == false)
        {
            query = query.Where(candidate => candidate.IsActive);
        }

        if (BranchInputRules.Clean(search) is string text)
        {
            query = UnitQueries.Search(query, text);
        }

        int totalCount = await query.CountAsync(cancellationToken);

        List<Unit> units = await query.OrderBy(candidate => candidate.EconomicNumber).ThenBy(candidate => candidate.Id).Skip(AuditQueryRules.SkipCount(page, pageSize)).Take(pageSize).ToListAsync(cancellationToken);

        List<UnitView> items = units.Select(UnitQueries.ToView).ToList();

        return new UnitListResult(UnitCommandStatus.Succeeded, new UnitPage(page, pageSize, totalCount, items));
    }

    public async Task<UnitView?> GetAsync(Guid unitId, CancellationToken cancellationToken)
    {
        Unit? unit = await FindAsync(unitId, cancellationToken);

        if (unit is null)
        {
            return null;
        }

        return UnitQueries.ToView(unit);
    }

    public async Task<UnitCommandResult> CreateAsync(UnitDetails details, CancellationToken cancellationToken)
    {
        UnitDetails normalized = UnitInputRules.Normalize(details);

        UnitCommandStatus? failure = UnitInputRules.Validate(normalized);

        if (failure is not null)
        {
            return new UnitCommandResult(failure.Value, null);
        }

        if (await UnitQueries.IsEconomicNumberTakenAsync(_context, normalized.EconomicNumber, Guid.Empty, cancellationToken))
        {
            return new UnitCommandResult(UnitCommandStatus.EconomicNumberTaken, null);
        }

        Unit unit = new Unit(_currentTenant.TenantId, normalized);

        _context.Set<Unit>().Add(unit);

        await _context.SaveChangesAsync(cancellationToken);

        return new UnitCommandResult(UnitCommandStatus.Succeeded, UnitQueries.ToView(unit));
    }

    public async Task<UnitCommandResult> UpdateAsync(Guid unitId, UnitDetails details, CancellationToken cancellationToken)
    {
        UnitDetails normalized = UnitInputRules.Normalize(details);

        UnitCommandStatus? failure = UnitInputRules.Validate(normalized);

        if (failure is not null)
        {
            return new UnitCommandResult(failure.Value, null);
        }

        Unit? unit = await FindAsync(unitId, cancellationToken);

        if (unit is null)
        {
            return new UnitCommandResult(UnitCommandStatus.NotFound, null);
        }

        if (unit.IsActive && await UnitQueries.IsEconomicNumberTakenAsync(_context, normalized.EconomicNumber, unitId, cancellationToken))
        {
            return new UnitCommandResult(UnitCommandStatus.EconomicNumberTaken, null);
        }

        unit.Update(normalized);

        await _context.SaveChangesAsync(cancellationToken);

        return new UnitCommandResult(UnitCommandStatus.Succeeded, UnitQueries.ToView(unit));
    }

    public async Task<UnitCommandResult> DeactivateAsync(Guid unitId, CancellationToken cancellationToken)
    {
        Unit? unit = await FindAsync(unitId, cancellationToken);

        if (unit is null)
        {
            return new UnitCommandResult(UnitCommandStatus.NotFound, null);
        }

        unit.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return new UnitCommandResult(UnitCommandStatus.Succeeded, UnitQueries.ToView(unit));
    }

    public async Task<UnitCommandResult> ReactivateAsync(Guid unitId, CancellationToken cancellationToken)
    {
        Unit? unit = await FindAsync(unitId, cancellationToken);

        if (unit is null)
        {
            return new UnitCommandResult(UnitCommandStatus.NotFound, null);
        }

        if (await UnitQueries.IsEconomicNumberTakenAsync(_context, unit.EconomicNumber, unitId, cancellationToken))
        {
            return new UnitCommandResult(UnitCommandStatus.EconomicNumberTaken, null);
        }

        unit.Reactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return new UnitCommandResult(UnitCommandStatus.Succeeded, UnitQueries.ToView(unit));
    }

    private async Task<Unit?> FindAsync(Guid unitId, CancellationToken cancellationToken)
    {
        return await _context.Set<Unit>().SingleOrDefaultAsync(candidate => candidate.Id == unitId, cancellationToken);
    }
}
