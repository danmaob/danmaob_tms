namespace DanmaobTms.Api.Companies;

public sealed record CompanyRequest(string? LegalName, string? TaxRegime, string? FiscalPostalCode, string? TimeZoneId);
