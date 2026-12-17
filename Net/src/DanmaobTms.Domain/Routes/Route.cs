using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Routes;

public class Route : TenantOwnedEntity, IAudited

{
    public Route(Guid tenantId, string name, string origin, string destination, int? distanceKm, int destinationTravelMinutes) : base(tenantId)
    {
        Validate(name, origin, destination, distanceKm, destinationTravelMinutes);
        Name = name;
        Origin = origin;
        Destination = destination;
        DistanceKm = distanceKm;
        DestinationTravelMinutes = destinationTravelMinutes;
        IsActive = true;
    }

    protected Route()
    {
        Name = string.Empty;
        Origin = string.Empty;
        Destination = string.Empty;
    }

    public string Name { get; private set; }

    public string Origin { get; private set; }

    public string Destination { get; private set; }

    public int? DistanceKm { get; private set; }

    public int DestinationTravelMinutes { get; private set; }

    public bool IsActive { get; private set; }

    public void Update(string name, string origin, string destination, int? distanceKm, int destinationTravelMinutes)
    {
        Validate(name, origin, destination, distanceKm, destinationTravelMinutes);
        Name = name;
        Origin = origin;
        Destination = destination;
        DistanceKm = distanceKm;
        DestinationTravelMinutes = destinationTravelMinutes;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Reactivate()
    {
        IsActive = true;
    }

    private static void Validate(string name, string origin, string destination, int? distanceKm, int destinationTravelMinutes)
    {
        if (RouteRules.IsValidName(name) == false)
        {
            throw new ArgumentException("The name of the route is not valid.", nameof(name));
        }

        if (RouteRules.IsValidPlace(origin) == false)
        {
            throw new ArgumentException("The origin of the route is not valid.", nameof(origin));
        }

        if (RouteRules.IsValidPlace(destination) == false)
        {
            throw new ArgumentException("The destination of the route is not valid.", nameof(destination));
        }

        if (RouteRules.IsValidDistance(distanceKm) == false)
        {
            throw new ArgumentException("The distance goes from 1 to 10000 km.", nameof(distanceKm));
        }

        if (RouteRules.IsValidTravelMinutes(destinationTravelMinutes) == false)
        {
            throw new ArgumentException("The travel time goes from 1 to 4320 minutes.", nameof(destinationTravelMinutes));
        }
    }
}
