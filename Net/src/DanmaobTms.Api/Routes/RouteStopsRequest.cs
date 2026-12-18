using System.Collections.Generic;

namespace DanmaobTms.Api.Routes;

public sealed record RouteStopsRequest(IReadOnlyList<StopRequest?>? Stops);
