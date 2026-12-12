namespace DanmaobTms.Api.Branches;

public sealed record BranchRequest(string? Name, string? PostalCode, string? Street, string? ExteriorNumber, string? InteriorNumber, string? Neighborhood, string? Municipality, string? State, string? ServiceOrderSeries, string? TripSeries, string? InvoiceSeries);
