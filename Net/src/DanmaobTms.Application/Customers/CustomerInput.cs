namespace DanmaobTms.Application.Customers;

public sealed record CustomerInput(string Rfc, string LegalName, string TaxRegime, string FiscalPostalCode, string? CfdiUse, string? TaxResidence, string? ForeignTaxId, int? CreditDays);
