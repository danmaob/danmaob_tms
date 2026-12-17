using System;
using DanmaobTms.Domain.Routes;
using Xunit;

namespace DanmaobTms.Tests.Domain.Routes;

public sealed class RouteTests
{
    private static readonly Guid TenantId = Guid.Parse("1c2d3e4f-5a6b-4c7d-8e9f-0a1b2c3d4e5f");

    [Fact]
    public void Constructor_ValidData_KeepsItActive()
    {
        Route route = new Route(TenantId, "Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 120);
        Assert.Equal(TenantId, route.TenantId);
        Assert.Equal("Irapuato - Laredo", route.Name);
        Assert.Equal("Irapuato, Gto.", route.Origin);
        Assert.Equal("Nuevo Laredo, Tamps.", route.Destination);
        Assert.Equal(860, route.DistanceKm);
        Assert.Equal(120, route.DestinationTravelMinutes);
        Assert.True(route.IsActive);
    }

    [Fact]
    public void Constructor_WithoutDistance_KeepsItEmpty()
    {
        Route route = new Route(TenantId, "Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", null, 120);
        Assert.Null(route.DistanceKm);
    }

    [Fact]
    public void Constructor_EmptyName_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Route(TenantId, "", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 120));
        Assert.Equal("name", exception.ParamName);
        Assert.StartsWith("The name of the route is not valid.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyOrigin_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Route(TenantId, "Irapuato - Laredo", " ", "Nuevo Laredo, Tamps.", 860, 120));
        Assert.Equal("origin", exception.ParamName);
        Assert.StartsWith("The origin of the route is not valid.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyDestination_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Route(TenantId, "Irapuato - Laredo", "Irapuato, Gto.", "", 860, 120));
        Assert.Equal("destination", exception.ParamName);
        Assert.StartsWith("The destination of the route is not valid.", exception.Message);
    }

    [Fact]
    public void Constructor_ZeroDistance_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Route(TenantId, "Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 0, 120));
        Assert.Equal("distanceKm", exception.ParamName);
        Assert.StartsWith("The distance goes from 1 to 10000 km.", exception.Message);
    }

    [Fact]
    public void Constructor_ZeroTravelMinutes_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Route(TenantId, "Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 0));
        Assert.Equal("destinationTravelMinutes", exception.ParamName);
        Assert.StartsWith("The travel time goes from 1 to 4320 minutes.", exception.Message);
    }

    [Fact]
    public void Update_ValidData_ChangesTheRoute()
    {
        Route route = new Route(TenantId, "Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 120);
        route.Update("Celaya - Laredo", "Celaya, Gto.", "Laredo, Tamps.", null, 90);
        Assert.Equal("Celaya - Laredo", route.Name);
        Assert.Equal("Celaya, Gto.", route.Origin);
        Assert.Equal("Laredo, Tamps.", route.Destination);
        Assert.Null(route.DistanceKm);
        Assert.Equal(90, route.DestinationTravelMinutes);
    }

    [Fact]
    public void Update_EmptyOrigin_KeepsThePreviousData()
    {
        Route route = new Route(TenantId, "Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 120);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => route.Update("Celaya - Laredo", "", "Laredo, Tamps.", null, 90));
        Assert.Equal("origin", exception.ParamName);
        Assert.Equal("Irapuato - Laredo", route.Name);
        Assert.Equal("Irapuato, Gto.", route.Origin);
    }

    [Fact]
    public void Deactivate_ThenReactivate_IsActiveAgain()
    {
        Route route = new Route(TenantId, "Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 120);
        route.Deactivate();
        Assert.False(route.IsActive);
        route.Reactivate();
        Assert.True(route.IsActive);
    }
}
