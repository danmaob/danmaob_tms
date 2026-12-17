namespace DanmaobTms.Api.Customers;

public sealed record CustomerRequest(string? Rfc, string? LegalName, string? TaxRegime, string? FiscalPostalCode, string? CfdiUse, string? TaxResidence, string? ForeignTaxId, int? CreditDays);
