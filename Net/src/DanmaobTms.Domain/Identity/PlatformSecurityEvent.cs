using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class PlatformSecurityEvent : Entity
{
    public const int IpAddressMaxLength = 45;

    public PlatformSecurityEventType EventType { get; private set; }

    public Guid? PlatformAdminId { get; private set; }

    public string? IpAddress { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public PlatformSecurityEvent(PlatformSecurityEventType eventType, Guid? platformAdminId, string? ipAddress, DateTimeOffset occurredAt)
    {
        if (Enum.IsDefined(eventType) == false)
            throw new ArgumentException("A platform security event requires a valid type.", nameof(eventType));

        if (platformAdminId == Guid.Empty)
            throw new ArgumentException("A platform security event administrator id cannot be empty.", nameof(platformAdminId));

        if (ipAddress is not null && string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("An IP address cannot be blank.", nameof(ipAddress));

        if (ipAddress is not null && ipAddress.Length > IpAddressMaxLength)
            throw new ArgumentException("An IP address has at most 45 characters.", nameof(ipAddress));

        if (occurredAt.Offset != TimeSpan.Zero)
            throw new ArgumentException("A platform security event time must be in UTC.", nameof(occurredAt));

        EventType = eventType;
        PlatformAdminId = platformAdminId;
        IpAddress = ipAddress;
        OccurredAt = occurredAt;
    }

    protected PlatformSecurityEvent()
    {
    }
}
