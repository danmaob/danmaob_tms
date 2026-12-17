using DanmaobTms.Application.Routes;
using DanmaobTms.Infrastructure.Routes;
using Xunit;

namespace DanmaobTms.Tests.Routes;

public sealed class RouteInputRulesTests
{
    [Fact]
    public void Normalize_Route_TrimsTheTexts()
    {
        RouteInput input = new RouteInput(" Irapuato - Laredo ", " Irapuato, Gto. ", " Nuevo Laredo, Tamps. ", 860, 120);
        RouteInput normalized = RouteInputRules.Normalize(input);
        Assert.Equal("Irapuato - Laredo", normalized.Name);
        Assert.Equal("Irapuato, Gto.", normalized.Origin);
        Assert.Equal("Nuevo Laredo, Tamps.", normalized.Destination);
        Assert.Equal(860, normalized.DistanceKm);
        Assert.Equal(120, normalized.DestinationTravelMinutes);
    }

    [Fact]
    public void Validate_ValidInputWithoutDistance_ReturnsNull()
    {
        RouteInput input = new RouteInput("Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", null, 120);
        RouteCommandStatus? status = RouteInputRules.Validate(input);
        Assert.Null(status);
    }

    [Theory]
    [InlineData("", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", null, 120, RouteCommandStatus.InvalidName)]
    [InlineData("Irapuato - Laredo", "", "Nuevo Laredo, Tamps.", null, 120, RouteCommandStatus.InvalidPlace)]
    [InlineData("Irapuato - Laredo", "Irapuato, Gto.", "", null, 120, RouteCommandStatus.InvalidPlace)]
    [InlineData("Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 0, 120, RouteCommandStatus.InvalidDistance)]
    [InlineData("Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 0, RouteCommandStatus.InvalidTravelTime)]
    public void Validate_InvalidValue_ReturnsItsStatus(string name, string origin, string destination, int? distanceKm, int destinationTravelMinutes, RouteCommandStatus expected)
    {
        RouteInput input = new RouteInput(name, origin, destination, distanceKm, destinationTravelMinutes);
        RouteCommandStatus? status = RouteInputRules.Validate(input);
        Assert.Equal(expected, status);
    }

    [Fact]
    public void NormalizeStop_Stop_TrimsTheName()
    {
        StopInput input = new StopInput(" Caseta San Luis ", 180, 30);
        StopInput normalized = RouteInputRules.NormalizeStop(input);
        Assert.Equal("Caseta San Luis", normalized.Name);
        Assert.Equal(180, normalized.TravelMinutes);
        Assert.Equal(30, normalized.DwellMinutes);
    }

    [Theory]
    [InlineData("Caseta San Luis", 180, 0, null)]
    [InlineData("", 180, 30, RouteCommandStatus.InvalidStop)]
    [InlineData("Caseta San Luis", 0, 30, RouteCommandStatus.InvalidTravelTime)]
    [InlineData("Caseta San Luis", 180, 1441, RouteCommandStatus.InvalidStop)]
    public void ValidateStop_Values_ReturnsTheExpectedStatus(string name, int travelMinutes, int dwellMinutes, RouteCommandStatus? expected)
    {
        StopInput input = new StopInput(name, travelMinutes, dwellMinutes);
        RouteCommandStatus? status = RouteInputRules.ValidateStop(input);
        Assert.Equal(expected, status);
    }
}
