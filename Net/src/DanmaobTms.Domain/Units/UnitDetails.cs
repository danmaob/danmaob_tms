namespace DanmaobTms.Domain.Units;

public sealed record UnitDetails(string EconomicNumber, string? Brand, string? Model, string PermitType, string PermitNumber, string VehicleConfiguration, decimal WeightTons, string Plate, int ModelYear, string LiabilityInsurer, string LiabilityPolicy, string? EnvironmentalInsurer, string? EnvironmentalPolicy, UnitOwnership Ownership, UnitLessor? Lessor);
