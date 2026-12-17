namespace DanmaobTms.Domain.Routes;

public static class RouteRules
{
    public const int NameMaxLength = 100;

    public const int PlaceMaxLength = 100;

    public const int StopNameMaxLength = 100;

    public const int MinDistanceKm = 1;

    public const int MaxDistanceKm = 10000;

    public const int MinTravelMinutes = 1;

    public const int MaxTravelMinutes = 4320;

    public const int MaxDwellMinutes = 1440;

    public const int MinMaxStops = 1;

    public const int MaxMaxStops = 200;

    public const int DefaultMaxStops = 30;

    public static bool IsValidName(string name)
    {
        return string.IsNullOrWhiteSpace(name) == false && name.Length <= NameMaxLength;
    }

    public static bool IsValidPlace(string place)
    {
        return string.IsNullOrWhiteSpace(place) == false && place.Length <= PlaceMaxLength;
    }

    public static bool IsValidStopName(string name)
    {
        return string.IsNullOrWhiteSpace(name) == false && name.Length <= StopNameMaxLength;
    }

    public static bool IsValidDistance(int? distanceKm)
    {
        return distanceKm is null || (distanceKm.Value >= MinDistanceKm && distanceKm.Value <= MaxDistanceKm);
    }

    public static bool IsValidTravelMinutes(int minutes)
    {
        return minutes >= MinTravelMinutes && minutes <= MaxTravelMinutes;
    }

    public static bool IsValidDwellMinutes(int minutes)
    {
        return minutes >= 0 && minutes <= MaxDwellMinutes;
    }

    public static bool IsValidMaxStops(int maxStops)
    {
        return maxStops >= MinMaxStops && maxStops <= MaxMaxStops;
    }
}
