using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using DanmaobTms.Tests.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class PlatformAuditLogTests
{
    private static readonly Guid AdminA = Guid.Parse("5c6d7e8f-9a0b-4c1d-8e2f-3a4b5c6d7e8f");
    private static readonly Guid EntityA = Guid.Parse("6d7e8f9a-0b1c-4d2e-9f3a-4b5c6d7e8f9a");

    [Fact]
    public async Task ListAsync_TwoEntries_ReturnsTheNewestFirst()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        context.Set<PlatformAuditEntry>().Add(new PlatformAuditEntry(AdminA, "Tenant", EntityA, AuditOperation.Created, null, "first", SessionDatabase.Now));
        context.Set<PlatformAuditEntry>().Add(new PlatformAuditEntry(AdminA, "Tenant", EntityA, AuditOperation.Modified, "first", "second", SessionDatabase.Now.AddMinutes(5)));
        await context.SaveChangesAsync();
        PlatformAuditLog auditLog = new PlatformAuditLog(context);
        IReadOnlyList<PlatformAuditRecord> records = await auditLog.ListAsync(CancellationToken.None);
        Assert.Equal(2, records.Count);
        Assert.Equal("Modified", records[0].Operation);
        Assert.Equal("Created", records[1].Operation);
    }

    [Fact]
    public async Task ListAsync_OneEntry_MapsEveryValue()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PlatformAuditEntry entry = new PlatformAuditEntry(AdminA, "Tenant", EntityA, AuditOperation.Created, null, "new values", SessionDatabase.Now);
        context.Set<PlatformAuditEntry>().Add(entry);
        await context.SaveChangesAsync();
        PlatformAuditLog auditLog = new PlatformAuditLog(context);
        IReadOnlyList<PlatformAuditRecord> records = await auditLog.ListAsync(CancellationToken.None);
        PlatformAuditRecord record = Assert.Single(records);
        Assert.Equal(entry.Id, record.Id);
        Assert.Equal(SessionDatabase.Now, record.OccurredAt);
        Assert.Equal(AdminA, record.PlatformAdminId);
        Assert.Equal("Tenant", record.EntityName);
        Assert.Equal(EntityA, record.EntityId);
        Assert.Equal("Created", record.Operation);
        Assert.Null(record.OldValues);
        Assert.Equal("new values", record.NewValues);
    }
}
