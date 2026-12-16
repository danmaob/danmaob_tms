using System;

namespace DanmaobTms.Application.Customers;

public sealed record CustomerSummary(Guid Id, string Rfc, string LegalName, string TaxRegime, string FiscalPostalCode, string? CfdiUse, string? TaxResidence, string? ForeignTaxId, int CreditDays, bool IsActive);
