namespace DanmaobTms.Application.Customers;

public sealed record AddressCommandResult(CustomerCommandStatus Status, AddressSummary? Address);
