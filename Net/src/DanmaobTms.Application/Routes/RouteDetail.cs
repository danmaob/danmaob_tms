using System.Collections.Generic;

namespace DanmaobTms.Application.Routes;

public sealed record RouteDetail(RouteSummary Route, IReadOnlyList<StopSummary> Stops);
