namespace DanmaobTms.Application.Customers;

public sealed record CustomerListResult(CustomerCommandStatus Status, CustomerPage Page);
