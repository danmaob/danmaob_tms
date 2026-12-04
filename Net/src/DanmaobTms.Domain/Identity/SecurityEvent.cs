using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class SecurityEvent : Entity
{
    public const int IpAddressMaxLength = 45;
    public SecurityEventType EventType { get; private set; }
    public Guid? UserId { get; private set; }
    public Guid? TenantId { get; private set; }
    public string? IpAddress { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }

    public SecurityEvent(SecurityEventType eventType, Guid? userId, Guid? tenantId, string? ipAddress, DateTimeOffset occurredAt)
    {
        if (Enum.IsDefined(eventType) == false)
        {
            throw new ArgumentException("A security event requires a valid type.", nameof(eventType));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A security event user id cannot be empty.", nameof(userId));
        }

        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("A security event company id cannot be empty.", nameof(tenantId));
        }

        if (ipAddress is not null && string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ArgumentException("An IP address cannot be blank.", nameof(ipAddress));
        }

        if (ipAddress is not null && ipAddress.Length > IpAddressMaxLength)
        {
            throw new ArgumentException("An IP address has at most 45 characters.", nameof(ipAddress));
        }

        if (occurredAt.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("A security event time must be in UTC.", nameof(occurredAt));
        }

        EventType = eventType;
        UserId = userId;
        TenantId = tenantId;
        IpAddress = ipAddress;
        OccurredAt = occurredAt;
    }

    protected SecurityEvent()
    {
    }
}
