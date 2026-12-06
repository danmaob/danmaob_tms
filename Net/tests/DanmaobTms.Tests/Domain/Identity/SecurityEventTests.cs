using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class SecurityEventTests
{
    private static readonly Guid UserA = Guid.Parse("2f3a4b5c-6d7e-4f8a-9b0c-1d2e3f4a5b6c");
    private static readonly Guid TenantA = Guid.Parse("3a4b5c6d-7e8f-4a9b-8c0d-2e3f4a5b6c7d");
    private static readonly DateTimeOffset OccurredAt = new DateTimeOffset(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);
    private const string IpAddress = "203.0.113.7";

    [Fact]
    public void Constructor_LoginFailedWithoutUser_KeepsValues()
    {
        SecurityEvent securityEvent = new SecurityEvent(SecurityEventType.LoginFailed, null, null, IpAddress, OccurredAt);
        Assert.NotEqual(Guid.Empty, securityEvent.Id);
        Assert.Equal(SecurityEventType.LoginFailed, securityEvent.EventType);
        Assert.Null(securityEvent.UserId);
        Assert.Null(securityEvent.TenantId);
        Assert.Equal(IpAddress, securityEvent.IpAddress);
        Assert.Equal(OccurredAt, securityEvent.OccurredAt);
    }

    [Fact]
    public void Constructor_LoginSucceeded_KeepsUserAndCompany()
    {
        SecurityEvent securityEvent = new SecurityEvent(SecurityEventType.LoginSucceeded, UserA, TenantA, null, OccurredAt);
        Assert.Equal(UserA, securityEvent.UserId);
        Assert.Equal(TenantA, securityEvent.TenantId);
        Assert.Null(securityEvent.IpAddress);
    }

    [Fact]
    public void SecurityEventType_HasTheSevenEvents()
    {
        SecurityEventType[] values = Enum.GetValues<SecurityEventType>();
        Assert.Equal(7, values.Length);
        Assert.Equal(1, (int)SecurityEventType.LoginSucceeded);
        Assert.Equal(2, (int)SecurityEventType.LoginFailed);
        Assert.Equal(3, (int)SecurityEventType.LockedOut);
        Assert.Equal(4, (int)SecurityEventType.RefreshTokenReused);
        Assert.Equal(5, (int)SecurityEventType.LoggedOut);
        Assert.Equal(6, (int)SecurityEventType.PasswordResetRequested);
        Assert.Equal(7, (int)SecurityEventType.PasswordReset);
    }

    [Fact]
    public void Constructor_UndefinedType_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new SecurityEvent((SecurityEventType)0, UserA, TenantA, IpAddress, OccurredAt));
        Assert.Equal("eventType", exception.ParamName);
        Assert.StartsWith("A security event requires a valid type.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyUserId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new SecurityEvent(SecurityEventType.LoginSucceeded, Guid.Empty, TenantA, IpAddress, OccurredAt));
        Assert.Equal("userId", exception.ParamName);
        Assert.StartsWith("A security event user id cannot be empty.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyTenantId_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new SecurityEvent(SecurityEventType.LoginSucceeded, UserA, Guid.Empty, IpAddress, OccurredAt));
        Assert.Equal("tenantId", exception.ParamName);
        Assert.StartsWith("A security event company id cannot be empty.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankIpAddress_ThrowsArgumentException(string ipAddress)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new SecurityEvent(SecurityEventType.LoginFailed, null, null, ipAddress, OccurredAt));
        Assert.Equal("ipAddress", exception.ParamName);
        Assert.StartsWith("An IP address cannot be blank.", exception.Message);
    }

    [Fact]
    public void Constructor_IpAddressOf45Characters_KeepsIt()
    {
        string ipAddress = new string('1', 45);
        SecurityEvent securityEvent = new SecurityEvent(SecurityEventType.LoginFailed, null, null, ipAddress, OccurredAt);
        Assert.Equal(ipAddress, securityEvent.IpAddress);
    }

    [Fact]
    public void Constructor_IpAddressOf46Characters_ThrowsArgumentException()
    {
        string ipAddress = new string('1', 46);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new SecurityEvent(SecurityEventType.LoginFailed, null, null, ipAddress, OccurredAt));
        Assert.Equal("ipAddress", exception.ParamName);
        Assert.StartsWith("An IP address has at most 45 characters.", exception.Message);
    }

    [Fact]
    public void Constructor_TimeNotUtc_ThrowsArgumentException()
    {
        DateTimeOffset localTime = new DateTimeOffset(2026, 12, 4, 4, 0, 0, TimeSpan.FromHours(-6));
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new SecurityEvent(SecurityEventType.LoginFailed, null, null, IpAddress, localTime));
        Assert.Equal("occurredAt", exception.ParamName);
        Assert.StartsWith("A security event time must be in UTC.", exception.Message);
    }
}
