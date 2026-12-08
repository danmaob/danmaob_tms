using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class PlatformSecurityEventTests
{
    private static readonly Guid AdminA = Guid.Parse("5c6d7e8f-9a0b-4c1d-8e2f-3a4b5c6d7e8f");
    private static readonly DateTimeOffset OccurredAt = new DateTimeOffset(2026, 12, 8, 10, 0, 0, TimeSpan.Zero);
    private const string IpAddress = "203.0.113.9";

    [Fact]
    public void Constructor_LoginFailedWithoutAdmin_KeepsValues()
    {
        PlatformSecurityEvent securityEvent = new PlatformSecurityEvent(PlatformSecurityEventType.LoginFailed, null, IpAddress, OccurredAt);
        Assert.NotEqual(Guid.Empty, securityEvent.Id);
        Assert.Equal(PlatformSecurityEventType.LoginFailed, securityEvent.EventType);
        Assert.Null(securityEvent.PlatformAdminId);
        Assert.Equal(IpAddress, securityEvent.IpAddress);
        Assert.Equal(OccurredAt, securityEvent.OccurredAt);
    }

    [Fact]
    public void Constructor_LoginSucceeded_KeepsAdmin()
    {
        PlatformSecurityEvent securityEvent = new PlatformSecurityEvent(PlatformSecurityEventType.LoginSucceeded, AdminA, null, OccurredAt);
        Assert.Equal(AdminA, securityEvent.PlatformAdminId);
        Assert.Null(securityEvent.IpAddress);
    }

    [Fact]
    public void PlatformSecurityEventType_HasTheThreeEvents()
    {
        PlatformSecurityEventType[] values = Enum.GetValues<PlatformSecurityEventType>();
        Assert.Equal(3, values.Length);
        Assert.Equal(1, (int)PlatformSecurityEventType.LoginSucceeded);
        Assert.Equal(2, (int)PlatformSecurityEventType.LoginFailed);
        Assert.Equal(3, (int)PlatformSecurityEventType.LockedOut);
    }

    [Fact]
    public void Constructor_UndefinedType_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformSecurityEvent((PlatformSecurityEventType)0, AdminA, IpAddress, OccurredAt));
        Assert.Equal("eventType", exception.ParamName);
        Assert.StartsWith("A platform security event requires a valid type.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyAdminId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformSecurityEvent(PlatformSecurityEventType.LoginSucceeded, Guid.Empty, IpAddress, OccurredAt));
        Assert.Equal("platformAdminId", exception.ParamName);
        Assert.StartsWith("A platform security event administrator id cannot be empty.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankIpAddress_ThrowsArgumentException(string ipAddress)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformSecurityEvent(PlatformSecurityEventType.LoginFailed, null, ipAddress, OccurredAt));
        Assert.Equal("ipAddress", exception.ParamName);
        Assert.StartsWith("An IP address cannot be blank.", exception.Message);
    }

    [Fact]
    public void Constructor_IpAddressOf45Characters_KeepsIt()
    {
        string ipAddress = new string('1', 45);
        PlatformSecurityEvent securityEvent = new PlatformSecurityEvent(PlatformSecurityEventType.LoginFailed, null, ipAddress, OccurredAt);
        Assert.Equal(ipAddress, securityEvent.IpAddress);
    }

    [Fact]
    public void Constructor_IpAddressOf46Characters_ThrowsArgumentException()
    {
        string ipAddress = new string('1', 46);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformSecurityEvent(PlatformSecurityEventType.LoginFailed, null, ipAddress, OccurredAt));
        Assert.Equal("ipAddress", exception.ParamName);
        Assert.StartsWith("An IP address has at most 45 characters.", exception.Message);
    }

    [Fact]
    public void Constructor_TimeNotUtc_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new PlatformSecurityEvent(PlatformSecurityEventType.LoginFailed, null, IpAddress, new DateTimeOffset(2026, 12, 8, 4, 0, 0, TimeSpan.FromHours(-6))));
        Assert.Equal("occurredAt", exception.ParamName);
        Assert.StartsWith("A platform security event time must be in UTC.", exception.Message);
    }
}
