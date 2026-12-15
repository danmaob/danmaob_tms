using System;

namespace DanmaobTms.Application.Auditing;

public sealed record CompanyAuditRecord(Guid Id, DateTimeOffset OccurredAt, Guid? UserId, string EntityName, Guid EntityId, string Operation, string? OldValues, string? NewValues);
