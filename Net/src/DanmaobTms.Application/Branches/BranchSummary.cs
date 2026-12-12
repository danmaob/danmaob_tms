using System;

namespace DanmaobTms.Application.Branches;

public sealed record BranchSummary(Guid Id, string Name, bool IsMain, string PostalCode, string? Street, string? ExteriorNumber, string? InteriorNumber, string? Neighborhood, string? Municipality, string? State, string? ServiceOrderSeries, string? TripSeries, string? InvoiceSeries);
