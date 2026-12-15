using System;
using DanmaobTms.Domain.Auditing;

namespace DanmaobTms.Application.Auditing;

public sealed record AuditFilter(DateOnly? From, DateOnly? To, string? EntityName, Guid? UserId, AuditOperation? Operation);
