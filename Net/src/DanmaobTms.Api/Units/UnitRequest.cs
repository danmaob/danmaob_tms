using DanmaobTms.Domain.Units;

namespace DanmaobTms.Api.Units;

public sealed record UnitRequest(string? EconomicNumber, string? Brand, string? Model, string? PermitType, string? PermitNumber, string? VehicleConfiguration, decimal? WeightTons, string? Plate, int? ModelYear, string? LiabilityInsurer, string? LiabilityPolicy, string? EnvironmentalInsurer, string? EnvironmentalPolicy, UnitOwnership? Ownership, LessorRequest? Lessor);
