using System;

namespace DanmaobTms.Application.Routes;

public sealed record RouteSummary(Guid Id, string Name, string Origin, string Destination, int? DistanceKm, int DestinationTravelMinutes, bool IsActive);
