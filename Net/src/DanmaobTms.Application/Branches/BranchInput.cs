namespace DanmaobTms.Application.Branches;

public sealed record BranchInput(string Name, string PostalCode, string? Street, string? ExteriorNumber, string? InteriorNumber, string? Neighborhood, string? Municipality, string? State, string ServiceOrderSeries, string TripSeries, string InvoiceSeries);
