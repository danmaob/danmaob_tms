using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Routes;

public class RoutePolicy : TenantOwnedEntity, IAudited

{
    public RoutePolicy(Guid tenantId, int maxStops) : base(tenantId)
    {
        if (RouteRules.IsValidMaxStops(maxStops) == false)
        {
            throw new ArgumentException("The maximum of stops goes from 1 to 200.", nameof(maxStops));
        }

        MaxStops = maxStops;
    }

    protected RoutePolicy()
    {
    }

    public int MaxStops { get; private set; }

    public void ChangeMaxStops(int maxStops)
    {
        if (RouteRules.IsValidMaxStops(maxStops) == false)
        {
            throw new ArgumentException("The maximum of stops goes from 1 to 200.", nameof(maxStops));
        }

        MaxStops = maxStops;
    }
}
