using System;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Common;
using Xunit;

namespace DanmaobTms.Tests.Domain.Auditing;

public sealed class AuditEntryTests
{
    private static readonly Guid TenantA = Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d");
    private static readonly Guid AccountA = Guid.Parse("2b3c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e");
    private static readonly Guid UserA = Guid.Parse("3c4d5e6f-7a8b-4c9d-8e0f-2a3b4c5d6e7f");
    private static readonly Guid EntityA = Guid.Parse("4d5e6f7a-8b9c-4d0e-9f1a-3b4c5d6e7f8a");
    private static readonly DateTimeOffset OccurredAt = new DateTimeOffset(2026, 12, 3, 15, 30, 0, TimeSpan.Zero);
    private const string OldJson = "{\"Name\":\"Trafico\"}";
    private const string NewJson = "{\"Name\":\"Monitoreo\"}";

    [Fact]
    public void Constructor_ModifiedEntry_KeepsEveryValue()
    {
        AuditEntry entry = new AuditEntry(TenantA, AccountA, UserA, "Role", EntityA, AuditOperation.Modified, OldJson, NewJson, OccurredAt);

        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal(TenantA, entry.TenantId);
        Assert.Equal(AccountA, entry.CustomerAccountId);
        Assert.Equal(UserA, entry.UserId);
        Assert.Equal("Role", entry.EntityName);
        Assert.Equal(EntityA, entry.EntityId);
        Assert.Equal(AuditOperation.Modified, entry.Operation);
        Assert.Equal(OldJson, entry.OldValues);
        Assert.Equal(NewJson, entry.NewValues);
        Assert.Equal(OccurredAt, entry.OccurredAt);
    }

    [Fact]
    public void Constructor_SystemEntryWithoutCompany_KeepsNulls()
    {
        AuditEntry entry = new AuditEntry(null, AccountA, null, "User", EntityA, AuditOperation.Created, null, NewJson, OccurredAt);

        Assert.Null(entry.TenantId);
        Assert.Equal(AccountA, entry.CustomerAccountId);
        Assert.Null(entry.UserId);
        Assert.Equal(AuditOperation.Created, entry.Operation);
        Assert.Null(entry.OldValues);
        Assert.Equal(NewJson, entry.NewValues);
    }

    [Fact]
    public void Constructor_DeletedEntry_KeepsOldValuesOnly()
    {
        AuditEntry entry = new AuditEntry(TenantA, null, UserA, "Role", EntityA, AuditOperation.Deleted, OldJson, null, OccurredAt);

        Assert.Null(entry.CustomerAccountId);
        Assert.Equal(AuditOperation.Deleted, entry.Operation);
        Assert.Equal(OldJson, entry.OldValues);
        Assert.Null(entry.NewValues);
    }

    [Fact]
    public void Constructor_EmptyTenantId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(Guid.Empty, AccountA, UserA, "Role", EntityA, AuditOperation.Modified, OldJson, NewJson, OccurredAt));
        Assert.Equal("tenantId", exception.ParamName);
        Assert.StartsWith("An audit entry tenant id cannot be empty.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyCustomerAccountId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, Guid.Empty, UserA, "Role", EntityA, AuditOperation.Modified, OldJson, NewJson, OccurredAt));
        Assert.Equal("customerAccountId", exception.ParamName);
        Assert.StartsWith("An audit entry customer account id cannot be empty.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyUserId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, Guid.Empty, "Role", EntityA, AuditOperation.Modified, OldJson, NewJson, OccurredAt));
        Assert.Equal("userId", exception.ParamName);
        Assert.StartsWith("An audit entry user id cannot be empty.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankEntityName_ThrowsArgumentException(string entityName)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, UserA, entityName, EntityA, AuditOperation.Modified, OldJson, NewJson, OccurredAt));
        Assert.Equal("entityName", exception.ParamName);
        Assert.StartsWith("An audit entry requires an entity name.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyEntityId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, UserA, "Role", Guid.Empty, AuditOperation.Modified, OldJson, NewJson, OccurredAt));
        Assert.Equal("entityId", exception.ParamName);
        Assert.StartsWith("An audit entry requires an entity id.", exception.Message);
    }

    [Fact]
    public void Constructor_UndefinedOperation_ThrowsArgumentException()
    {
        AuditOperation operation = (AuditOperation)99;
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, UserA, "Role", EntityA, operation, OldJson, NewJson, OccurredAt));
        Assert.Equal("operation", exception.ParamName);
        Assert.StartsWith("An audit entry requires a valid operation.", exception.Message);
    }

    [Fact]
    public void Constructor_TimeNotInUtc_ThrowsArgumentException()
    {
        DateTimeOffset localTime = new DateTimeOffset(2026, 12, 3, 9, 30, 0, TimeSpan.FromHours(-6));
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, UserA, "Role", EntityA, AuditOperation.Modified, OldJson, NewJson, localTime));
        Assert.Equal("occurredAt", exception.ParamName);
        Assert.StartsWith("An audit entry time must be in UTC.", exception.Message);
    }

    [Fact]
    public void Constructor_CreatedWithOldValues_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, UserA, "Role", EntityA, AuditOperation.Created, OldJson, NewJson, OccurredAt));
        Assert.Equal("oldValues", exception.ParamName);
        Assert.StartsWith("A created entry has no old values.", exception.Message);
    }

    [Fact]
    public void Constructor_CreatedWithoutNewValues_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, UserA, "Role", EntityA, AuditOperation.Created, null, null, OccurredAt));
        Assert.Equal("newValues", exception.ParamName);
        Assert.StartsWith("A created entry requires new values.", exception.Message);
    }

    [Fact]
    public void Constructor_DeletedWithoutOldValues_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, UserA, "Role", EntityA, AuditOperation.Deleted, null, null, OccurredAt));
        Assert.Equal("oldValues", exception.ParamName);
        Assert.StartsWith("A deleted entry requires old values.", exception.Message);
    }

    [Fact]
    public void Constructor_DeletedWithNewValues_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, UserA, "Role", EntityA, AuditOperation.Deleted, OldJson, NewJson, OccurredAt));
        Assert.Equal("newValues", exception.ParamName);
        Assert.StartsWith("A deleted entry has no new values.", exception.Message);
    }

    [Fact]
    public void Constructor_ModifiedWithoutOldValues_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, UserA, "Role", EntityA, AuditOperation.Modified, null, NewJson, OccurredAt));
        Assert.Equal("oldValues", exception.ParamName);
        Assert.StartsWith("A modified entry requires old values.", exception.Message);
    }

    [Fact]
    public void Constructor_ModifiedWithoutNewValues_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AuditEntry(TenantA, AccountA, UserA, "Role", EntityA, AuditOperation.Modified, OldJson, null, OccurredAt));
        Assert.Equal("newValues", exception.ParamName);
        Assert.StartsWith("A modified entry requires new values.", exception.Message);
    }

    [Fact]
    public void AuditEntry_IsNeitherCompanyOwnedNorAudited()
    {
        Assert.False(typeof(ITenantOwned).IsAssignableFrom(typeof(AuditEntry)));
        Assert.False(typeof(IAudited).IsAssignableFrom(typeof(AuditEntry)));
    }
}
