using System;
using System.Threading.Tasks;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Auditing;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Auditing;

public static class AuditDatabase
{
    public static readonly DateOnly JanuaryFirst = new DateOnly(2026, 1, 1);

    public static readonly DateOnly JanuaryLast = new DateOnly(2026, 1, 31);

    public static readonly DateTimeOffset JanuaryTenth = new DateTimeOffset(2026, 1, 10, 18, 0, 0, TimeSpan.Zero);

    public static readonly DateTimeOffset JanuaryEleventh = new DateTimeOffset(2026, 1, 11, 18, 0, 0, TimeSpan.Zero);

    public static readonly DateTimeOffset JanuaryTwelfth = new DateTimeOffset(2026, 1, 12, 18, 0, 0, TimeSpan.Zero);

    public static readonly Guid TenantB = Guid.Parse("3c4d5e6f-7a8b-4c9d-8e0f-1a2b3c4d5e6f");

    public static readonly Guid OtherUserId = Guid.Parse("4d5e6f7a-8b9c-4d0e-9f1a-2b3c4d5e6f7a");

    public static async Task<AuditEntry> AddEntryAsync(DbContextOptions<TmsDbContext> options, Guid? tenantId, Guid? userId, string entityName, AuditOperation operation, DateTimeOffset occurredAt)
    {
        string? oldValues = operation == AuditOperation.Created ? null : "{}";

        string? newValues = operation == AuditOperation.Deleted ? null : "{}";

        AuditEntry entry = new AuditEntry(tenantId, null, userId, entityName, Guid.NewGuid(), operation, oldValues, newValues, occurredAt);

        using TmsDbContext context = SessionDatabase.CreateContext(options);

        context.Set<AuditEntry>().Add(entry);

        await context.SaveChangesAsync();

        return entry;
    }

    public static async Task<SecurityEvent> AddEventAsync(DbContextOptions<TmsDbContext> options, Guid? tenantId, Guid? userId, SecurityEventType eventType, DateTimeOffset occurredAt)
    {
        SecurityEvent securityEvent = new SecurityEvent(eventType, userId, tenantId, "10.0.0.1", occurredAt);

        using TmsDbContext context = SessionDatabase.CreateContext(options);

        context.Set<SecurityEvent>().Add(securityEvent);

        await context.SaveChangesAsync();

        return securityEvent;
    }

    public static async Task ChangeTimeZoneAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, string timeZoneId)
    {
        using TmsDbContext context = SessionDatabase.CreateContext(options);

        Tenant tenant = await context.Set<Tenant>().SingleAsync(candidate => candidate.Id == tenantId);

        tenant.ChangeTimeZone(timeZoneId);

        await context.SaveChangesAsync();
    }

    public static CompanyAuditLog CreateAuditLog(TmsDbContext context, Guid tenantId)
    {
        return new CompanyAuditLog(context, new FixedCurrentTenant(tenantId));
    }

    public static CompanySecurityLog CreateSecurityLog(TmsDbContext context, Guid tenantId)
    {
        return new CompanySecurityLog(context, new FixedCurrentTenant(tenantId));
    }
}
