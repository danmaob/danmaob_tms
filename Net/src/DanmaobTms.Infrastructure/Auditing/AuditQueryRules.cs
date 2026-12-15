using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Auditing;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Auditing;

public static class AuditQueryRules
{
    public static bool IsValidPage(int page, int pageSize)
    {
        return page >= AuditPaging.FirstPage && pageSize >= 1 && pageSize <= AuditPaging.MaxPageSize;
    }

    public static bool IsValidRange(DateOnly? from, DateOnly? to)
    {
        if (from is null)
        {
            return true;
        }

        if (to is null)
        {
            return true;
        }

        return from.Value <= to.Value;
    }

    public static int SkipCount(int page, int pageSize)
    {
        return (page - 1) * pageSize;
    }

    public static DateTimeOffset ToUtcStart(DateOnly date, TimeZoneInfo timeZone)
    {
        DateTime localStart = date.ToDateTime(TimeOnly.MinValue);
        DateTime utcStart = TimeZoneInfo.ConvertTimeToUtc(localStart, timeZone);
        return new DateTimeOffset(utcStart, TimeSpan.Zero);
    }

    public static DateTimeOffset ToCompanyTime(DateTimeOffset value, TimeZoneInfo timeZone)
    {
        return TimeZoneInfo.ConvertTime(value, timeZone);
    }

    public static async Task<TimeZoneInfo> FindTimeZoneAsync(TmsDbContext context, Guid tenantId, CancellationToken cancellationToken)
    {
        Tenant tenant = await context.Set<Tenant>().AsNoTracking().SingleAsync(candidate => candidate.Id == tenantId, cancellationToken);
        return TimeZoneInfo.FindSystemTimeZoneById(tenant.TimeZoneId);
    }
}
