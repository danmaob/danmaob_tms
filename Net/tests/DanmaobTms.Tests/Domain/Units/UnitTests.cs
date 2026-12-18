using System;
using DanmaobTms.Domain.Units;
using DanmaobTms.Tests.Units;
using Xunit;

namespace DanmaobTms.Tests.Domain.Units;

public sealed class UnitTests
{
    private static readonly Guid TenantId = Guid.Parse("7a8b9c0d-1e2f-4a3b-8c4d-5e6f7a8b9c0d");

    [Fact]
    public void Constructor_ValidOwnedUnit_KeepsItActive()
    {
        Unit unit = new Unit(TenantId, UnitDatabase.CreateDetails("ECO-01"));
        Assert.Equal(TenantId, unit.TenantId);
        Assert.Equal("ECO-01", unit.EconomicNumber);
        Assert.Equal("Kenworth", unit.Brand);
        Assert.Equal("TPAF01", unit.PermitType);
        Assert.Equal("T3S2", unit.VehicleConfiguration);
        Assert.Equal(9.5m, unit.WeightTons);
        Assert.Equal("501AA1", unit.Plate);
        Assert.Equal(2022, unit.ModelYear);
        Assert.Equal("RC-123456", unit.LiabilityPolicy);
        Assert.Null(unit.EnvironmentalPolicy);
        Assert.Equal(UnitOwnership.Owned, unit.Ownership);
        Assert.Null(unit.LessorName);
        Assert.True(unit.IsActive);
    }

    [Fact]
    public void Constructor_LeasedUnit_KeepsItsLessor()
    {
        Unit unit = new Unit(TenantId, UnitDatabase.CreateLeasedDetails("ECO-02"));
        Assert.Equal(UnitOwnership.Leased, unit.Ownership);
        Assert.Equal("Arrendadora del Bajio", unit.LessorName);
        Assert.Equal("ABA010101AB1", unit.LessorRfc);
        Assert.Null(unit.LessorForeignTaxId);
        Assert.Equal("PT03", unit.LessorTransportPart);
        Assert.Equal("MA-7788", unit.EnvironmentalPolicy);
    }

    [Fact]
    public void Constructor_InvalidPlate_ThrowsNamingTheField()
    {
        UnitDetails details = UnitDatabase.CreateDetails("ECO-01") with { Plate = "AB-1" };
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Unit(TenantId, details));
        Assert.Equal("details", exception.ParamName);
        Assert.StartsWith("The field Plate of the unit is not valid.", exception.Message);
    }

    [Fact]
    public void Update_LeasedDetails_ChangesTheUnit()
    {
        Unit unit = new Unit(TenantId, UnitDatabase.CreateDetails("ECO-01"));
        unit.Update(UnitDatabase.CreateLeasedDetails("ECO-09"));
        Assert.Equal("ECO-09", unit.EconomicNumber);
        Assert.Equal("Cascadia", unit.Model);
        Assert.Equal(UnitOwnership.Leased, unit.Ownership);
        Assert.Equal("Arrendadora del Bajio", unit.LessorName);
    }

    [Fact]
    public void Update_OwnedAfterLeased_ClearsTheLessor()
    {
        Unit unit = new Unit(TenantId, UnitDatabase.CreateLeasedDetails("ECO-02"));
        unit.Update(UnitDatabase.CreateDetails("ECO-02"));
        Assert.Equal(UnitOwnership.Owned, unit.Ownership);
        Assert.Null(unit.LessorName);
        Assert.Null(unit.LessorRfc);
        Assert.Null(unit.LessorTransportPart);
    }

    [Fact]
    public void Update_InvalidWeight_KeepsThePreviousData()
    {
        Unit unit = new Unit(TenantId, UnitDatabase.CreateDetails("ECO-01"));
        UnitDetails details = UnitDatabase.CreateDetails("ECO-09") with { WeightTons = 0m };
        ArgumentException exception = Assert.Throws<ArgumentException>(() => unit.Update(details));
        Assert.StartsWith("The field Weight of the unit is not valid.", exception.Message);
        Assert.Equal("ECO-01", unit.EconomicNumber);
        Assert.Equal(9.5m, unit.WeightTons);
    }

    [Fact]
    public void Deactivate_ThenReactivate_IsActiveAgain()
    {
        Unit unit = new Unit(TenantId, UnitDatabase.CreateDetails("ECO-01"));
        unit.Deactivate();
        Assert.False(unit.IsActive);
        unit.Reactivate();
        Assert.True(unit.IsActive);
    }
}
