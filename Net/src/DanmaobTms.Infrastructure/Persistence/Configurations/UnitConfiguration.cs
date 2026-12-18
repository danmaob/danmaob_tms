using DanmaobTms.Domain.Customers;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Domain.Units;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public const string ActiveEconomicNumberFilter = "[IsActive] = 1";

    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Units");

        builder.HasKey(unit => unit.Id);

        builder.Property(unit => unit.Id).ValueGeneratedNever();

        builder.Property(unit => unit.TenantId).IsRequired();

        builder.Property(unit => unit.EconomicNumber).IsRequired().HasMaxLength(UnitRules.EconomicNumberMaxLength);

        builder.Property(unit => unit.Brand).HasMaxLength(UnitRules.DescriptionMaxLength);

        builder.Property(unit => unit.Model).HasMaxLength(UnitRules.DescriptionMaxLength);

        builder.Property(unit => unit.PermitType).IsRequired().HasMaxLength(UnitRules.CatalogKeyMaxLength);

        builder.Property(unit => unit.PermitNumber).IsRequired().HasMaxLength(UnitRules.PermitNumberMaxLength);

        builder.Property(unit => unit.VehicleConfiguration).IsRequired().HasMaxLength(UnitRules.CatalogKeyMaxLength);

        builder.Property(unit => unit.WeightTons).IsRequired().HasPrecision(5, 2);

        builder.Property(unit => unit.Plate).IsRequired().HasMaxLength(UnitRules.PlateMaxLength);

        builder.Property(unit => unit.ModelYear).IsRequired();

        builder.Property(unit => unit.LiabilityInsurer).IsRequired().HasMaxLength(UnitRules.InsurerMaxLength);

        builder.Property(unit => unit.LiabilityPolicy).IsRequired().HasMaxLength(UnitRules.PolicyMaxLength);

        builder.Property(unit => unit.EnvironmentalInsurer).HasMaxLength(UnitRules.InsurerMaxLength);

        builder.Property(unit => unit.EnvironmentalPolicy).HasMaxLength(UnitRules.PolicyMaxLength);

        builder.Property(unit => unit.Ownership).IsRequired();

        builder.Property(unit => unit.LessorName).HasMaxLength(UnitRules.LessorNameMaxLength);

        builder.Property(unit => unit.LessorRfc).HasMaxLength(CustomerRules.RfcMaxLength);

        builder.Property(unit => unit.LessorForeignTaxId).HasMaxLength(UnitRules.ForeignTaxIdMaxLength);

        builder.Property(unit => unit.LessorTaxResidence).HasMaxLength(CustomerRules.CountryCodeLength);

        builder.Property(unit => unit.LessorTransportPart).HasMaxLength(UnitRules.CatalogKeyMaxLength);

        builder.Property(unit => unit.IsActive).IsRequired();

        builder.HasOne<Tenant>().WithMany().HasForeignKey(unit => unit.TenantId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(unit => new { unit.TenantId, unit.EconomicNumber }).IsUnique().HasFilter(ActiveEconomicNumberFilter);
    }
}
