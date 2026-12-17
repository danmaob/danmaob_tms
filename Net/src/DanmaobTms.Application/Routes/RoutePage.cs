using System.Collections.Generic;

namespace DanmaobTms.Application.Routes;

public sealed record RoutePage(int Page, int PageSize, int TotalCount, IReadOnlyList<RouteSummary> Items);
