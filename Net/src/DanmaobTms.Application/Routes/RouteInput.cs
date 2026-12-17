namespace DanmaobTms.Application.Routes;

public sealed record RouteInput(string Name, string Origin, string Destination, int? DistanceKm, int DestinationTravelMinutes);
