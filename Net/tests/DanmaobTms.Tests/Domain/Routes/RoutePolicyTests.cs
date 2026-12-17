using System;
using DanmaobTms.Domain.Routes;
using Xunit;

namespace DanmaobTms.Tests.Domain.Routes;

public sealed class RoutePolicyTests
{
    private static readonly Guid TenantId = Guid.Parse("4f5a6b7c-8d9e-4f0a-9b1c-3d4e5f6a7b8c");

    [Fact]
    public void Constructor_ValidMax_KeepsIt()
    {
        RoutePolicy policy = new RoutePolicy(TenantId, 45);
        Assert.Equal(TenantId, policy.TenantId);
        Assert.Equal(45, policy.MaxStops);
    }

    [Fact]
    public void Constructor_ZeroMax_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RoutePolicy(TenantId, 0));
        Assert.Equal("maxStops", exception.ParamName);
        Assert.StartsWith("The maximum of stops goes from 1 to 200.", exception.Message);
    }

    [Fact]
    public void ChangeMaxStops_ValidMax_ChangesIt()
    {
        RoutePolicy policy = new RoutePolicy(TenantId, 30);
        policy.ChangeMaxStops(200);
        Assert.Equal(200, policy.MaxStops);
    }

    [Fact]
    public void ChangeMaxStops_TooMany_KeepsThePreviousMax()
    {
        RoutePolicy policy = new RoutePolicy(TenantId, 30);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => policy.ChangeMaxStops(201));
        Assert.Equal("maxStops", exception.ParamName);
        Assert.Equal(30, policy.MaxStops);
    }
}
