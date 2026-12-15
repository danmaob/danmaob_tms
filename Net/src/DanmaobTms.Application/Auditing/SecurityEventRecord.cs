using System;

namespace DanmaobTms.Application.Auditing;

public sealed record SecurityEventRecord(Guid Id, DateTimeOffset OccurredAt, Guid? UserId, string EventType, string? IpAddress);
