namespace DanmaobTms.Application.Customers;

public sealed record ContactCommandResult(CustomerCommandStatus Status, ContactSummary? Contact);
