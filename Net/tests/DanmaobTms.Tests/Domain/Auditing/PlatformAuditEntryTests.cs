using System;
using DanmaobTms.Domain.Auditing;
using Xunit;

namespace DanmaobTms.Tests.Domain.Auditing;

public sealed class PlatformAuditEntryTests
{
    private static readonly Guid AdminA = Guid.Parse("5c6d7e8f-9a0b-4c1d-8e2f-3a4b5c6d7e8f");
    private static readonly Guid EntityA = Guid.Parse("6d7e8f9a-0b1c-4d2e-9f3a-4b5c6d7e8f9a");
    private static readonly DateTimeOffset OccurredAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Constructor_ValidData_KeepsValues()
    {
        PlatformAuditEntry entry = new PlatformAuditEntry(AdminA, "Tenant", EntityA, AuditOperation.Created, null, "new values", OccurredAt);
        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal(AdminA, entry.PlatformAdminId);
        Assert.Equal("Tenant", entry.EntityName);
        Assert.Equal(EntityA, entry.EntityId);
        Assert.Equal(AuditOperation.Created, entry.Operation);
        Assert.Null(entry.OldValues);
        Assert.Equal("new values", entry.NewValues);
        Assert.Equal(OccurredAt, entry.OccurredAt);
    }

    [Fact]
    public void Constructor_EmptyAdmin_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformAuditEntry(Guid.Empty, "Tenant", EntityA, AuditOperation.Created, null, "{}", OccurredAt));
        Assert.Equal("platformAdminId", exception.ParamName);
        Assert.StartsWith("A platform audit entry requires an administrator.", exception.Message);
    }

    [Fact]
    public void Constructor_BlankEntityName_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformAuditEntry(AdminA, "   ", EntityA, AuditOperation.Created, null, "{}", OccurredAt));
        Assert.Equal("entityName", exception.ParamName);
        Assert.StartsWith("A platform audit entry requires an entity name.", exception.Message);
    }

    [Fact]
    public void Constructor_LongEntityName_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformAuditEntry(AdminA, new string('A', 101), EntityA, AuditOperation.Created, null, "{}", OccurredAt));
        Assert.Equal("entityName", exception.ParamName);
        Assert.StartsWith("An entity name has at most 100 characters.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyEntityId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformAuditEntry(AdminA, "Tenant", Guid.Empty, AuditOperation.Created, null, "{}", OccurredAt));
        Assert.Equal("entityId", exception.ParamName);
        Assert.StartsWith("A platform audit entry requires an entity id.", exception.Message);
    }

    [Fact]
    public void Constructor_UndefinedOperation_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformAuditEntry(AdminA, "Tenant", EntityA, (AuditOperation)0, null, "{}", OccurredAt));
        Assert.Equal("operation", exception.ParamName);
        Assert.StartsWith("A platform audit entry requires a valid operation.", exception.Message);
    }

    [Fact]
    public void Constructor_TimeNotInUtc_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformAuditEntry(AdminA, "Tenant", EntityA, AuditOperation.Created, null, "{}", new DateTimeOffset(2026, 12, 12, 4, 0, 0, TimeSpan.FromHours(-6))));
        Assert.Equal("occurredAt", exception.ParamName);
        Assert.StartsWith("A platform audit entry time must be in UTC.", exception.Message);
    }
}
