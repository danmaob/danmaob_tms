using System;

namespace DanmaobTms.Application.Companies;

public sealed record CompanyProfile(Guid Id, string Rfc, string LegalName, string? TaxRegime, string? FiscalPostalCode, string TimeZoneId);
