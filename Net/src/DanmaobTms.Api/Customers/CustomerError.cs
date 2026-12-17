namespace DanmaobTms.Api.Customers;

public sealed record CustomerError(int StatusCode, string Code, string MessageKey);
