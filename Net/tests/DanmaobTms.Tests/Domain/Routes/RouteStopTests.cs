using System;
using DanmaobTms.Domain.Routes;
using Xunit;

namespace DanmaobTms.Tests.Domain.Routes;

public sealed class RouteStopTests
{
    private static readonly Guid TenantId = Guid.Parse("2d3e4f5a-6b7c-4d8e-9f0a-1b2c3d4e5f6a");
    private static readonly Guid RouteId = Guid.Parse("3e4f5a6b-7c8d-4e9f-8a0b-2c3d4e5f6a7b");

    [Fact]
    public void Constructor_ValidData_KeepsIt()
    {
        RouteStop stop = new RouteStop(TenantId, RouteId, 1, "Caseta San Luis", 180, 30);
        Assert.Equal(TenantId, stop.TenantId);
        Assert.Equal(RouteId, stop.RouteId);
        Assert.Equal(1, stop.Position);
        Assert.Equal("Caseta San Luis", stop.Name);
        Assert.Equal(180, stop.TravelMinutes);
        Assert.Equal(30, stop.DwellMinutes);
    }

    [Fact]
    public void Constructor_WithoutDwell_KeepsZero()
    {
        RouteStop stop = new RouteStop(TenantId, RouteId, 2, "Caseta San Luis", 180, 0);
        Assert.Equal(0, stop.DwellMinutes);
    }

    [Fact]
    public void Constructor_EmptyRoute_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RouteStop(TenantId, Guid.Empty, 1, "Caseta San Luis", 180, 30));
        Assert.Equal("routeId", exception.ParamName);
        Assert.StartsWith("A stop requires its route.", exception.Message);
    }

    [Fact]
    public void Constructor_ZeroPosition_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RouteStop(TenantId, RouteId, 0, "Caseta San Luis", 180, 30));
        Assert.Equal("position", exception.ParamName);
        Assert.StartsWith("The position of a stop starts at 1.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyName_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RouteStop(TenantId, RouteId, 1, "", 180, 30));
        Assert.Equal("name", exception.ParamName);
        Assert.StartsWith("The name of the stop is not valid.", exception.Message);
    }

    [Fact]
    public void Constructor_ZeroTravelMinutes_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RouteStop(TenantId, RouteId, 1, "Caseta San Luis", 0, 30));
        Assert.Equal("travelMinutes", exception.ParamName);
        Assert.StartsWith("The travel time goes from 1 to 4320 minutes.", exception.Message);
    }

    [Fact]
    public void Constructor_DwellTooLong_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RouteStop(TenantId, RouteId, 1, "Caseta San Luis", 180, 1441));
        Assert.Equal("dwellMinutes", exception.ParamName);
        Assert.StartsWith("The dwell time goes from 0 to 1440 minutes.", exception.Message);
    }
}
