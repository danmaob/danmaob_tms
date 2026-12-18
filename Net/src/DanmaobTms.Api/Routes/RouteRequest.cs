namespace DanmaobTms.Api.Routes;

public sealed record RouteRequest(string? Name, string? Origin, string? Destination, int? DistanceKm, int? DestinationTravelMinutes);
