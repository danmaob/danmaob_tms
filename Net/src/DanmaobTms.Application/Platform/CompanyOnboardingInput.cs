namespace DanmaobTms.Application.Platform;

public sealed record CompanyOnboardingInput(string Rfc, string LegalName, string PostalCode, string ServiceOrderSeries, string TripSeries, string InvoiceSeries, string AdministratorEmail, string AdministratorName);
