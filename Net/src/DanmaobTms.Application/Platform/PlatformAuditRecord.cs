using System;

namespace DanmaobTms.Application.Platform;

public sealed record PlatformAuditRecord(Guid Id, DateTimeOffset OccurredAt, Guid PlatformAdminId, string EntityName, Guid EntityId, string Operation, string? OldValues, string? NewValues);
