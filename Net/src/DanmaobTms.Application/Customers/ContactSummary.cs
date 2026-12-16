using System;

namespace DanmaobTms.Application.Customers;

public sealed record ContactSummary(Guid Id, string Name, string? Email, string? Phone, bool IsBilling);
