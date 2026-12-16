using System;

namespace DanmaobTms.Application.Customers;

public sealed record AddressSummary(Guid Id, string Name, string PostalCode, string? Street, string? ExteriorNumber, string? InteriorNumber, string? Neighborhood, string? Municipality, string? State);
