using DanmaobTms.Domain.Companies;
using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");
        builder.HasKey(tenant => tenant.Id);
        builder.Property(tenant => tenant.Id).ValueGeneratedNever();
        builder.Property(tenant => tenant.CustomerAccountId).IsRequired();
        builder.Property(tenant => tenant.Rfc).IsRequired().HasMaxLength(13);
        builder.Property(tenant => tenant.LegalName).IsRequired().HasMaxLength(300);
        builder.Property(tenant => tenant.IsActive).IsRequired();
        builder.Property(tenant => tenant.TaxRegime).HasMaxLength(3);
        builder.Property(tenant => tenant.FiscalPostalCode).HasMaxLength(5);
        builder.Property(tenant => tenant.TimeZoneId).IsRequired().HasMaxLength(64).HasDefaultValue(CompanyTimeZones.Default);
        builder.HasAlternateKey(tenant => new { tenant.Id, tenant.CustomerAccountId });
        builder.HasOne<CustomerAccount>()
            .WithMany()
            .HasForeignKey(tenant => tenant.CustomerAccountId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(tenant => tenant.Rfc)
            .IsUnique()
            .HasFilter("[IsActive] = 1");
    }
}
