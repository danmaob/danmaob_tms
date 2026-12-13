using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Auditing;

public class PlatformAuditEntry : Entity
{
    public const int EntityNameMaxLength = 100;

    public PlatformAuditEntry(Guid platformAdminId, string entityName, Guid entityId, AuditOperation operation, string? oldValues, string? newValues, DateTimeOffset occurredAt)
    {
        if (platformAdminId == Guid.Empty)
            throw new ArgumentException("A platform audit entry requires an administrator.", nameof(platformAdminId));

        if (string.IsNullOrWhiteSpace(entityName))
            throw new ArgumentException("A platform audit entry requires an entity name.", nameof(entityName));

        if (entityName.Length > EntityNameMaxLength)
            throw new ArgumentException("An entity name has at most 100 characters.", nameof(entityName));

        if (entityId == Guid.Empty)
            throw new ArgumentException("A platform audit entry requires an entity id.", nameof(entityId));

        if (Enum.IsDefined(operation) == false)
            throw new ArgumentException("A platform audit entry requires a valid operation.", nameof(operation));

        if (occurredAt.Offset != TimeSpan.Zero)
            throw new ArgumentException("A platform audit entry time must be in UTC.", nameof(occurredAt));

        PlatformAdminId = platformAdminId;
        EntityName = entityName;
        EntityId = entityId;
        Operation = operation;
        OldValues = oldValues;
        NewValues = newValues;
        OccurredAt = occurredAt;
    }

    protected PlatformAuditEntry()
    {
        EntityName = string.Empty;
    }

    public Guid PlatformAdminId { get; private set; }
    public string EntityName { get; private set; }
    public Guid EntityId { get; private set; }
    public AuditOperation Operation { get; private set; }
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
}
