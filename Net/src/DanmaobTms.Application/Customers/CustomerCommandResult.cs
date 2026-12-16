namespace DanmaobTms.Application.Customers;

public sealed record CustomerCommandResult(CustomerCommandStatus Status, CustomerSummary? Customer);
