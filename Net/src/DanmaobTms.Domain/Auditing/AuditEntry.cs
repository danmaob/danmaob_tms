using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Auditing;

public class AuditEntry : Entity
{
    public Guid? TenantId { get; private set; }
    public Guid? CustomerAccountId { get; private set; }
    public Guid? UserId { get; private set; }
    public string EntityName { get; private set; }
    public Guid EntityId { get; private set; }
    public AuditOperation Operation { get; private set; }
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }

    public AuditEntry(Guid? tenantId, Guid? customerAccountId, Guid? userId, string entityName, Guid entityId, AuditOperation operation, string? oldValues, string? newValues, DateTimeOffset occurredAt)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("An audit entry tenant id cannot be empty.", nameof(tenantId));
        if (customerAccountId == Guid.Empty)
            throw new ArgumentException("An audit entry customer account id cannot be empty.", nameof(customerAccountId));
        if (userId == Guid.Empty)
            throw new ArgumentException("An audit entry user id cannot be empty.", nameof(userId));
        if (string.IsNullOrWhiteSpace(entityName))
            throw new ArgumentException("An audit entry requires an entity name.", nameof(entityName));
        if (entityId == Guid.Empty)
            throw new ArgumentException("An audit entry requires an entity id.", nameof(entityId));
        if (!Enum.IsDefined(operation))
            throw new ArgumentException("An audit entry requires a valid operation.", nameof(operation));
        if (occurredAt.Offset != TimeSpan.Zero)
            throw new ArgumentException("An audit entry time must be in UTC.", nameof(occurredAt));
        if (operation == AuditOperation.Created && oldValues is not null)
            throw new ArgumentException("A created entry has no old values.", nameof(oldValues));
        if (operation == AuditOperation.Created && newValues is null)
            throw new ArgumentException("A created entry requires new values.", nameof(newValues));
        if (operation == AuditOperation.Deleted && oldValues is null)
            throw new ArgumentException("A deleted entry requires old values.", nameof(oldValues));
        if (operation == AuditOperation.Deleted && newValues is not null)
            throw new ArgumentException("A deleted entry has no new values.", nameof(newValues));
        if (operation == AuditOperation.Modified && oldValues is null)
            throw new ArgumentException("A modified entry requires old values.", nameof(oldValues));
        if (operation == AuditOperation.Modified && newValues is null)
            throw new ArgumentException("A modified entry requires new values.", nameof(newValues));

        TenantId = tenantId;
        CustomerAccountId = customerAccountId;
        UserId = userId;
        EntityName = entityName;
        EntityId = entityId;
        Operation = operation;
        OldValues = oldValues;
        NewValues = newValues;
        OccurredAt = occurredAt;
    }

    protected AuditEntry()
    {
        EntityName = string.Empty;
    }
}
