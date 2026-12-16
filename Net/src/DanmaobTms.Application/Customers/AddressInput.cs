namespace DanmaobTms.Application.Customers;

public sealed record AddressInput(string Name, string PostalCode, string? Street, string? ExteriorNumber, string? InteriorNumber, string? Neighborhood, string? Municipality, string? State);
