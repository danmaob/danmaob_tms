using DanmaobTms.Api.Routes;
using DanmaobTms.Application.Routes;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class RouteErrorsTests
{
    [Theory]
    [InlineData(RouteCommandStatus.NotFound, 404, "not_found", "Errors.NotFound")]
    [InlineData(RouteCommandStatus.InvalidName, 400, "invalid_route_name", "Errors.InvalidRouteName")]
    [InlineData(RouteCommandStatus.InvalidPlace, 400, "invalid_route_place", "Errors.InvalidRoutePlace")]
    [InlineData(RouteCommandStatus.InvalidDistance, 400, "invalid_route_distance", "Errors.InvalidRouteDistance")]
    [InlineData(RouteCommandStatus.InvalidTravelTime, 400, "invalid_route_travel_time", "Errors.InvalidRouteTravelTime")]
    [InlineData(RouteCommandStatus.InvalidStop, 400, "invalid_route_stop", "Errors.InvalidRouteStop")]
    [InlineData(RouteCommandStatus.TooManyStops, 400, "too_many_route_stops", "Errors.TooManyRouteStops")]
    [InlineData(RouteCommandStatus.NameTaken, 409, "route_name_taken", "Errors.RouteNameTaken")]
    [InlineData(RouteCommandStatus.InvalidPage, 400, "invalid_page", "Errors.InvalidPage")]
    [InlineData(RouteCommandStatus.InvalidMaxStops, 400, "invalid_max_stops", "Errors.InvalidMaxStops")]
    public void Describe_Status_ReturnsItsError(RouteCommandStatus status, int statusCode, string code, string messageKey)
    {
        RouteError error = RouteErrors.Describe(status);
        Assert.Equal(statusCode, error.StatusCode);
        Assert.Equal(code, error.Code);
        Assert.Equal(messageKey, error.MessageKey);
    }

    [Fact]
    public void InvalidRouteFilterCode_IsItsCode()
    {
        string code = RouteErrors.InvalidRouteFilterCode;
        Assert.Equal("invalid_route_filter", code);
    }
}
