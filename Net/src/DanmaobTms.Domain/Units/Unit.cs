using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Units;

public class Unit : TenantOwnedEntity, IAudited
{
    public Unit(Guid tenantId, UnitDetails details) : base(tenantId)
    {
        Apply(details);
        IsActive = true;
    }

    protected Unit()
    {
    }

    public string EconomicNumber { get; private set; } = string.Empty;

    public string? Brand { get; private set; }

    public string? Model { get; private set; }

    public string PermitType { get; private set; } = string.Empty;

    public string PermitNumber { get; private set; } = string.Empty;

    public string VehicleConfiguration { get; private set; } = string.Empty;

    public decimal WeightTons { get; private set; }

    public string Plate { get; private set; } = string.Empty;

    public int ModelYear { get; private set; }

    public string LiabilityInsurer { get; private set; } = string.Empty;

    public string LiabilityPolicy { get; private set; } = string.Empty;

    public string? EnvironmentalInsurer { get; private set; }

    public string? EnvironmentalPolicy { get; private set; }

    public UnitOwnership Ownership { get; private set; }

    public string? LessorName { get; private set; }

    public string? LessorRfc { get; private set; }

    public string? LessorForeignTaxId { get; private set; }

    public string? LessorTaxResidence { get; private set; }

    public string? LessorTransportPart { get; private set; }

    public bool IsActive { get; private set; }

    public void Update(UnitDetails details)
    {
        Apply(details);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Reactivate()
    {
        IsActive = true;
    }

    private void Apply(UnitDetails details)
    {
        UnitField? invalidField = UnitRules.FindInvalidField(details);

        if (invalidField is not null)
        {
            throw new ArgumentException("The field " + invalidField.Value + " of the unit is not valid.", nameof(details));
        }

        EconomicNumber = details.EconomicNumber;

        Brand = details.Brand;

        Model = details.Model;

        PermitType = details.PermitType;

        PermitNumber = details.PermitNumber;

        VehicleConfiguration = details.VehicleConfiguration;

        WeightTons = details.WeightTons;

        Plate = details.Plate;

        ModelYear = details.ModelYear;

        LiabilityInsurer = details.LiabilityInsurer;

        LiabilityPolicy = details.LiabilityPolicy;

        EnvironmentalInsurer = details.EnvironmentalInsurer;

        EnvironmentalPolicy = details.EnvironmentalPolicy;

        Ownership = details.Ownership;

        LessorName = details.Lessor?.Name;

        LessorRfc = details.Lessor?.Rfc;

        LessorForeignTaxId = details.Lessor?.ForeignTaxId;

        LessorTaxResidence = details.Lessor?.TaxResidence;

        LessorTransportPart = details.Lessor?.TransportPart;
    }
}
