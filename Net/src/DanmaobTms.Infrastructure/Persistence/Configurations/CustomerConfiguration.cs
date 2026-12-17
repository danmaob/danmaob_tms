using DanmaobTms.Domain.Companies;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public const string ActiveSpecificRfcFilter = "[IsActive] = 1 AND [Rfc] <> 'XEXX010101000' AND [Rfc] <> 'XAXX010101000'";

    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(customer => customer.Id);
        builder.Property(customer => customer.Id).ValueGeneratedNever();
        builder.Property(customer => customer.TenantId).IsRequired();
        builder.Property(customer => customer.Rfc).IsRequired().HasMaxLength(CustomerRules.RfcMaxLength);
        builder.Property(customer => customer.LegalName).IsRequired().HasMaxLength(CompanyRules.LegalNameMaxLength);
        builder.Property(customer => customer.TaxRegime).IsRequired().HasMaxLength(CompanyRules.TaxRegimeLength);
        builder.Property(customer => customer.FiscalPostalCode).IsRequired().HasMaxLength(CompanyRules.PostalCodeLength);
        builder.Property(customer => customer.CfdiUse).HasMaxLength(CustomerRules.CfdiUseLength);
        builder.Property(customer => customer.TaxResidence).HasMaxLength(CustomerRules.CountryCodeLength);
        builder.Property(customer => customer.ForeignTaxId).HasMaxLength(CustomerRules.ForeignTaxIdMaxLength);
        builder.Property(customer => customer.CreditDays).IsRequired();
        builder.Property(customer => customer.IsActive).IsRequired();
        builder.HasAlternateKey(customer => new { customer.Id, customer.TenantId });
        builder.HasOne<Tenant>().WithMany().HasForeignKey(customer => customer.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(customer => new { customer.TenantId, customer.Rfc }).IsUnique().HasFilter(ActiveSpecificRfcFilter);
        builder.HasIndex(customer => new { customer.TenantId, customer.LegalName });
    }
}
