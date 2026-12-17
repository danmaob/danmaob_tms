using DanmaobTms.Domain.Routes;
using Xunit;

namespace DanmaobTms.Tests.Domain.Routes;

public sealed class RouteRulesTests
{
    [Theory]
    [InlineData("Irapuato - Laredo", true)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    public void IsValidName_Value_ReturnsExpected(string name, bool expected)
    {
        bool result = RouteRules.IsValidName(name);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsValidName_HundredCharacters_ReturnsTrue()
    {
        string name = new string('A', 100);
        bool result = RouteRules.IsValidName(name);
        Assert.True(result);
    }

    [Fact]
    public void IsValidName_HundredAndOneCharacters_ReturnsFalse()
    {
        string name = new string('A', 101);
        bool result = RouteRules.IsValidName(name);
        Assert.False(result);
    }

    [Theory]
    [InlineData("Irapuato, Gto.", true)]
    [InlineData("", false)]
    [InlineData("  ", false)]
    public void IsValidPlace_Value_ReturnsExpected(string place, bool expected)
    {
        bool result = RouteRules.IsValidPlace(place);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsValidPlace_HundredAndOneCharacters_ReturnsFalse()
    {
        string place = new string('B', 101);
        bool result = RouteRules.IsValidPlace(place);
        Assert.False(result);
    }

    [Theory]
    [InlineData("Caseta San Luis", true)]
    [InlineData("", false)]
    public void IsValidStopName_Value_ReturnsExpected(string name, bool expected)
    {
        bool result = RouteRules.IsValidStopName(name);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData(1, true)]
    [InlineData(10000, true)]
    [InlineData(0, false)]
    [InlineData(10001, false)]
    public void IsValidDistance_Value_ReturnsExpected(int? distanceKm, bool expected)
    {
        bool result = RouteRules.IsValidDistance(distanceKm);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(4320, true)]
    [InlineData(0, false)]
    [InlineData(4321, false)]
    public void IsValidTravelMinutes_Value_ReturnsExpected(int minutes, bool expected)
    {
        bool result = RouteRules.IsValidTravelMinutes(minutes);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1440, true)]
    [InlineData(-1, false)]
    [InlineData(1441, false)]
    public void IsValidDwellMinutes_Value_ReturnsExpected(int minutes, bool expected)
    {
        bool result = RouteRules.IsValidDwellMinutes(minutes);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(200, true)]
    [InlineData(0, false)]
    [InlineData(201, false)]
    public void IsValidMaxStops_Value_ReturnsExpected(int maxStops, bool expected)
    {
        bool result = RouteRules.IsValidMaxStops(maxStops);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void DefaultMaxStops_IsThirty()
    {
        int result = RouteRules.DefaultMaxStops;
        Assert.Equal(30, result);
    }
}
