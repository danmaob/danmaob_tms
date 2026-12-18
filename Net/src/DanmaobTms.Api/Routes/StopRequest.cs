namespace DanmaobTms.Api.Routes;

public sealed record StopRequest(string? Name, int? TravelMinutes, int? DwellMinutes);
