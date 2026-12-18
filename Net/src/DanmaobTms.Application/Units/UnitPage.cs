using System.Collections.Generic;

namespace DanmaobTms.Application.Units;

public sealed record UnitPage(int Page, int PageSize, int TotalCount, IReadOnlyList<UnitView> Items);
