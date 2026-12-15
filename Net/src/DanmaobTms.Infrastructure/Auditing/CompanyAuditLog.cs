using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Auditing;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Auditing;

public sealed class CompanyAuditLog : ICompanyAuditLog
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public CompanyAuditLog(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<CompanyAuditResult> ListAsync(AuditFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (AuditQueryRules.IsValidPage(page, pageSize) == false)
        {
            return new CompanyAuditResult(AuditQueryStatus.InvalidPage, new CompanyAuditPage(page, pageSize, 0, []));
        }

        if (AuditQueryRules.IsValidRange(filter.From, filter.To) == false)
        {
            return new CompanyAuditResult(AuditQueryStatus.InvalidDateRange, new CompanyAuditPage(page, pageSize, 0, []));
        }

        if (filter.Operation is not null && Enum.IsDefined(filter.Operation.Value) == false)
        {
            return new CompanyAuditResult(AuditQueryStatus.InvalidFilter, new CompanyAuditPage(page, pageSize, 0, []));
        }

        TimeZoneInfo timeZone = await AuditQueryRules.FindTimeZoneAsync(_context, _currentTenant.TenantId, cancellationToken);

        IQueryable<AuditEntry> query = Query(filter, timeZone);

        int totalCount = await query.CountAsync(cancellationToken);

        List<AuditEntry> entries = await query.OrderByDescending(entry => entry.OccurredAt).ThenBy(entry => entry.Id).Skip(AuditQueryRules.SkipCount(page, pageSize)).Take(pageSize).ToListAsync(cancellationToken);

        List<CompanyAuditRecord> records = entries.Select(entry => ToRecord(entry, timeZone)).ToList();

        return new CompanyAuditResult(AuditQueryStatus.Succeeded, new CompanyAuditPage(page, pageSize, totalCount, records));
    }

    public async Task<CompanyAuditResult> ExportAsync(AuditFilter filter, CancellationToken cancellationToken)
    {
        if (AuditQueryRules.IsValidRange(filter.From, filter.To) == false)
        {
            return new CompanyAuditResult(AuditQueryStatus.InvalidDateRange, new CompanyAuditPage(AuditPaging.FirstPage, 0, 0, []));
        }

        if (filter.Operation is not null && Enum.IsDefined(filter.Operation.Value) == false)
        {
            return new CompanyAuditResult(AuditQueryStatus.InvalidFilter, new CompanyAuditPage(AuditPaging.FirstPage, 0, 0, []));
        }

        TimeZoneInfo timeZone = await AuditQueryRules.FindTimeZoneAsync(_context, _currentTenant.TenantId, cancellationToken);

        List<AuditEntry> entries = await Query(filter, timeZone).OrderByDescending(entry => entry.OccurredAt).ThenBy(entry => entry.Id).ToListAsync(cancellationToken);

        List<CompanyAuditRecord> records = entries.Select(entry => ToRecord(entry, timeZone)).ToList();

        return new CompanyAuditResult(AuditQueryStatus.Succeeded, new CompanyAuditPage(AuditPaging.FirstPage, records.Count, records.Count, records));
    }

    private IQueryable<AuditEntry> Query(AuditFilter filter, TimeZoneInfo timeZone)
    {
        Guid tenantId = _currentTenant.TenantId;

        IQueryable<AuditEntry> query = _context.Set<AuditEntry>().AsNoTracking().Where(entry => entry.TenantId == tenantId);

        if (filter.From is DateOnly fromDate)
        {
            query = query.Where(entry => entry.OccurredAt >= AuditQueryRules.ToUtcStart(fromDate, timeZone));
        }

        if (filter.To is DateOnly toDate)
        {
            query = query.Where(entry => entry.OccurredAt < AuditQueryRules.ToUtcStart(toDate.AddDays(1), timeZone));
        }

        if (filter.EntityName is string entityName)
        {
            query = query.Where(entry => entry.EntityName == entityName);
        }

        if (filter.UserId is Guid userId)
        {
            query = query.Where(entry => entry.UserId == userId);
        }

        if (filter.Operation is AuditOperation operation)
        {
            query = query.Where(entry => entry.Operation == operation);
        }

        return query;
    }

    private static CompanyAuditRecord ToRecord(AuditEntry entry, TimeZoneInfo timeZone)
    {
        return new CompanyAuditRecord(entry.Id, AuditQueryRules.ToCompanyTime(entry.OccurredAt, timeZone), entry.UserId, entry.EntityName, entry.EntityId, entry.Operation.ToString(), entry.OldValues, entry.NewValues);
    }
}
