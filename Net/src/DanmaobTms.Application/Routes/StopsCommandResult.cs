namespace DanmaobTms.Application.Routes;

public sealed record StopsCommandResult(RouteCommandStatus Status, RouteDetail? Detail);
