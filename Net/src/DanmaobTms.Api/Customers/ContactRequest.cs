namespace DanmaobTms.Api.Customers;

public sealed record ContactRequest(string? Name, string? Email, string? Phone, bool? IsBilling);
