namespace DanmaobTms.Api.Customers;

public sealed record AddressRequest(string? Name, string? PostalCode, string? Street, string? ExteriorNumber, string? InteriorNumber, string? Neighborhood, string? Municipality, string? State);
