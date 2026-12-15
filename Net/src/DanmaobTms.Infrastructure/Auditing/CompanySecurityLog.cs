using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Auditing;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Auditing;

public sealed class CompanySecurityLog : ICompanySecurityLog
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public CompanySecurityLog(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<SecurityEventResult> ListAsync(SecurityEventFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (AuditQueryRules.IsValidPage(page, pageSize) == false)
        {
            return new SecurityEventResult(AuditQueryStatus.InvalidPage, new SecurityEventPage(page, pageSize, 0, []));
        }

        if (AuditQueryRules.IsValidRange(filter.From, filter.To) == false)
        {
            return new SecurityEventResult(AuditQueryStatus.InvalidDateRange, new SecurityEventPage(page, pageSize, 0, []));
        }

        if (filter.EventType is not null && Enum.IsDefined(filter.EventType.Value) == false)
        {
            return new SecurityEventResult(AuditQueryStatus.InvalidFilter, new SecurityEventPage(page, pageSize, 0, []));
        }

        TimeZoneInfo timeZone = await AuditQueryRules.FindTimeZoneAsync(_context, _currentTenant.TenantId, cancellationToken);

        IQueryable<SecurityEvent> query = Query(filter, timeZone);

        int totalCount = await query.CountAsync(cancellationToken);

        List<SecurityEvent> securityEvents = await query.OrderByDescending(securityEvent => securityEvent.OccurredAt).ThenBy(securityEvent => securityEvent.Id).Skip(AuditQueryRules.SkipCount(page, pageSize)).Take(pageSize).ToListAsync(cancellationToken);

        List<SecurityEventRecord> records = securityEvents.Select(securityEvent => ToRecord(securityEvent, timeZone)).ToList();

        return new SecurityEventResult(AuditQueryStatus.Succeeded, new SecurityEventPage(page, pageSize, totalCount, records));
    }

    public async Task<SecurityEventResult> ExportAsync(SecurityEventFilter filter, CancellationToken cancellationToken)
    {
        if (AuditQueryRules.IsValidRange(filter.From, filter.To) == false)
        {
            return new SecurityEventResult(AuditQueryStatus.InvalidDateRange, new SecurityEventPage(AuditPaging.FirstPage, 0, 0, []));
        }

        if (filter.EventType is not null && Enum.IsDefined(filter.EventType.Value) == false)
        {
            return new SecurityEventResult(AuditQueryStatus.InvalidFilter, new SecurityEventPage(AuditPaging.FirstPage, 0, 0, []));
        }

        TimeZoneInfo timeZone = await AuditQueryRules.FindTimeZoneAsync(_context, _currentTenant.TenantId, cancellationToken);

        List<SecurityEvent> securityEvents = await Query(filter, timeZone).OrderByDescending(securityEvent => securityEvent.OccurredAt).ThenBy(securityEvent => securityEvent.Id).ToListAsync(cancellationToken);

        List<SecurityEventRecord> records = securityEvents.Select(securityEvent => ToRecord(securityEvent, timeZone)).ToList();

        return new SecurityEventResult(AuditQueryStatus.Succeeded, new SecurityEventPage(AuditPaging.FirstPage, records.Count, records.Count, records));
    }

    private IQueryable<SecurityEvent> Query(SecurityEventFilter filter, TimeZoneInfo timeZone)
    {
        Guid tenantId = _currentTenant.TenantId;

        IQueryable<SecurityEvent> query = _context.Set<SecurityEvent>().AsNoTracking().Where(securityEvent => securityEvent.TenantId == tenantId);

        if (filter.From is DateOnly fromDate)
        {
            query = query.Where(securityEvent => securityEvent.OccurredAt >= AuditQueryRules.ToUtcStart(fromDate, timeZone));
        }

        if (filter.To is DateOnly toDate)
        {
            query = query.Where(securityEvent => securityEvent.OccurredAt < AuditQueryRules.ToUtcStart(toDate.AddDays(1), timeZone));
        }

        if (filter.UserId is Guid userId)
        {
            query = query.Where(securityEvent => securityEvent.UserId == userId);
        }

        if (filter.EventType is SecurityEventType eventType)
        {
            query = query.Where(securityEvent => securityEvent.EventType == eventType);
        }

        return query;
    }

    private static SecurityEventRecord ToRecord(SecurityEvent securityEvent, TimeZoneInfo timeZone)
    {
        return new SecurityEventRecord(securityEvent.Id, AuditQueryRules.ToCompanyTime(securityEvent.OccurredAt, timeZone), securityEvent.UserId, securityEvent.EventType.ToString(), securityEvent.IpAddress);
    }
}
