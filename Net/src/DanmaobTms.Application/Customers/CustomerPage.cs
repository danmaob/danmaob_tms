using System.Collections.Generic;

namespace DanmaobTms.Application.Customers;

public sealed record CustomerPage(int Page, int PageSize, int TotalCount, IReadOnlyList<CustomerSummary> Items);
