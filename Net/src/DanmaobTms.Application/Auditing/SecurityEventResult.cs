namespace DanmaobTms.Application.Auditing;

public sealed record SecurityEventResult(AuditQueryStatus Status, SecurityEventPage Page);
