namespace DanmaobTms.Application.Customers;

public sealed record ContactInput(string Name, string? Email, string? Phone, bool IsBilling);
