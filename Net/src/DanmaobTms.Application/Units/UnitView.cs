using System;
using DanmaobTms.Domain.Units;

namespace DanmaobTms.Application.Units;

public sealed record UnitView(Guid Id, string EconomicNumber, string? Brand, string? Model, string PermitType, string PermitNumber, string VehicleConfiguration, decimal WeightTons, string Plate, int ModelYear, string LiabilityInsurer, string LiabilityPolicy, string? EnvironmentalInsurer, string? EnvironmentalPolicy, UnitOwnership Ownership, UnitLessor? Lessor, bool IsActive);
