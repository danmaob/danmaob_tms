using System.Collections.Generic;

namespace DanmaobTms.Application.Auditing;

public sealed record SecurityEventPage(int Page, int PageSize, int TotalCount, IReadOnlyList<SecurityEventRecord> Items);
