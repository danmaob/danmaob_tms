namespace DanmaobTms.Application.Routes;

public sealed record RouteCommandResult(RouteCommandStatus Status, RouteSummary? Route);
