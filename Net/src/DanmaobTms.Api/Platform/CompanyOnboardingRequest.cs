namespace DanmaobTms.Api.Platform;

public sealed record CompanyOnboardingRequest(string? Rfc, string? LegalName, string? PostalCode, string? ServiceOrderSeries, string? TripSeries, string? InvoiceSeries, string? AdministratorEmail, string? AdministratorName);
