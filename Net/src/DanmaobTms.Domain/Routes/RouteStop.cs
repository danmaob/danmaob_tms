using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Routes;

public class RouteStop : TenantOwnedEntity, IAudited

{
    public RouteStop(Guid tenantId, Guid routeId, int position, string name, int travelMinutes, int dwellMinutes) : base(tenantId)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("A stop requires its route.", nameof(routeId));
        }

        if (position < 1)
        {
            throw new ArgumentException("The position of a stop starts at 1.", nameof(position));
        }

        if (RouteRules.IsValidStopName(name) == false)
        {
            throw new ArgumentException("The name of the stop is not valid.", nameof(name));
        }

        if (RouteRules.IsValidTravelMinutes(travelMinutes) == false)
        {
            throw new ArgumentException("The travel time goes from 1 to 4320 minutes.", nameof(travelMinutes));
        }

        if (RouteRules.IsValidDwellMinutes(dwellMinutes) == false)
        {
            throw new ArgumentException("The dwell time goes from 0 to 1440 minutes.", nameof(dwellMinutes));
        }

        RouteId = routeId;
        Position = position;
        Name = name;
        TravelMinutes = travelMinutes;
        DwellMinutes = dwellMinutes;
    }

    protected RouteStop()
    {
        Name = string.Empty;
    }

    public Guid RouteId { get; private set; }

    public int Position { get; private set; }

    public string Name { get; private set; }

    public int TravelMinutes { get; private set; }

    public int DwellMinutes { get; private set; }
}
