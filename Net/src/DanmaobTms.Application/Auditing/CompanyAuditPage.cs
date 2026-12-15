using System.Collections.Generic;

namespace DanmaobTms.Application.Auditing;

public sealed record CompanyAuditPage(int Page, int PageSize, int TotalCount, IReadOnlyList<CompanyAuditRecord> Items);
