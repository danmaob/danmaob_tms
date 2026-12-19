namespace DanmaobTms.Api.Units;

public sealed record LessorRequest(string? Name, string? Rfc, string? ForeignTaxId, string? TaxResidence, string? TransportPart);
