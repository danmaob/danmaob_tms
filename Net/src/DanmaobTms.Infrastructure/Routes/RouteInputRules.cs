using DanmaobTms.Application.Routes;
using DanmaobTms.Domain.Routes;

namespace DanmaobTms.Infrastructure.Routes;

public static class RouteInputRules
{
    public static RouteInput Normalize(RouteInput input)
    {
        return new RouteInput(input.Name.Trim(), input.Origin.Trim(), input.Destination.Trim(), input.DistanceKm, input.DestinationTravelMinutes);
    }

    public static RouteCommandStatus? Validate(RouteInput input)
    {
        if (RouteRules.IsValidName(input.Name) == false)
        {
            return RouteCommandStatus.InvalidName;
        }
        if (RouteRules.IsValidPlace(input.Origin) == false)
        {
            return RouteCommandStatus.InvalidPlace;
        }
        if (RouteRules.IsValidPlace(input.Destination) == false)
        {
            return RouteCommandStatus.InvalidPlace;
        }
        if (RouteRules.IsValidDistance(input.DistanceKm) == false)
        {
            return RouteCommandStatus.InvalidDistance;
        }
        if (RouteRules.IsValidTravelMinutes(input.DestinationTravelMinutes) == false)
        {
            return RouteCommandStatus.InvalidTravelTime;
        }
        return null;
    }

    public static StopInput NormalizeStop(StopInput input)
    {
        return new StopInput(input.Name.Trim(), input.TravelMinutes, input.DwellMinutes);
    }

    public static RouteCommandStatus? ValidateStop(StopInput input)
    {
        if (RouteRules.IsValidStopName(input.Name) == false)
        {
            return RouteCommandStatus.InvalidStop;
        }
        if (RouteRules.IsValidTravelMinutes(input.TravelMinutes) == false)
        {
            return RouteCommandStatus.InvalidTravelTime;
        }
        if (RouteRules.IsValidDwellMinutes(input.DwellMinutes) == false)
        {
            return RouteCommandStatus.InvalidStop;
        }
        return null;
    }
}
