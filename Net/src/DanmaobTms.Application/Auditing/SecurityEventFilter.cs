using System;
using DanmaobTms.Domain.Identity;

namespace DanmaobTms.Application.Auditing;

public sealed record SecurityEventFilter(DateOnly? From, DateOnly? To, Guid? UserId, SecurityEventType? EventType);
