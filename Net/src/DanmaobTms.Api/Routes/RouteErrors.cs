using DanmaobTms.Api.Errors;
using DanmaobTms.Application.Routes;
using Microsoft.AspNetCore.Http;

namespace DanmaobTms.Api.Routes;

public static class RouteErrors
{
    public const string NotFoundCode = "not_found";

    public const string InvalidRouteNameCode = "invalid_route_name";

    public const string InvalidRoutePlaceCode = "invalid_route_place";

    public const string InvalidRouteDistanceCode = "invalid_route_distance";

    public const string InvalidRouteTravelTimeCode = "invalid_route_travel_time";

    public const string InvalidRouteStopCode = "invalid_route_stop";

    public const string TooManyRouteStopsCode = "too_many_route_stops";

    public const string RouteNameTakenCode = "route_name_taken";

    public const string InvalidPageCode = "invalid_page";

    public const string InvalidMaxStopsCode = "invalid_max_stops";

    public const string InvalidRouteFilterCode = "invalid_route_filter";

    public static RouteError Describe(RouteCommandStatus status)
    {
        if (status == RouteCommandStatus.NotFound)
            return new RouteError(StatusCodes.Status404NotFound, NotFoundCode, ErrorMessageKeys.NotFound);

        if (status == RouteCommandStatus.InvalidName)
            return new RouteError(StatusCodes.Status400BadRequest, InvalidRouteNameCode, ErrorMessageKeys.InvalidRouteName);

        if (status == RouteCommandStatus.InvalidPlace)
            return new RouteError(StatusCodes.Status400BadRequest, InvalidRoutePlaceCode, ErrorMessageKeys.InvalidRoutePlace);

        if (status == RouteCommandStatus.InvalidDistance)
            return new RouteError(StatusCodes.Status400BadRequest, InvalidRouteDistanceCode, ErrorMessageKeys.InvalidRouteDistance);

        if (status == RouteCommandStatus.InvalidTravelTime)
            return new RouteError(StatusCodes.Status400BadRequest, InvalidRouteTravelTimeCode, ErrorMessageKeys.InvalidRouteTravelTime);

        if (status == RouteCommandStatus.InvalidStop)
            return new RouteError(StatusCodes.Status400BadRequest, InvalidRouteStopCode, ErrorMessageKeys.InvalidRouteStop);

        if (status == RouteCommandStatus.TooManyStops)
            return new RouteError(StatusCodes.Status400BadRequest, TooManyRouteStopsCode, ErrorMessageKeys.TooManyRouteStops);

        if (status == RouteCommandStatus.NameTaken)
            return new RouteError(StatusCodes.Status409Conflict, RouteNameTakenCode, ErrorMessageKeys.RouteNameTaken);

        if (status == RouteCommandStatus.InvalidPage)
            return new RouteError(StatusCodes.Status400BadRequest, InvalidPageCode, ErrorMessageKeys.InvalidPage);

        return new RouteError(StatusCodes.Status400BadRequest, InvalidMaxStopsCode, ErrorMessageKeys.InvalidMaxStops);
    }
}
