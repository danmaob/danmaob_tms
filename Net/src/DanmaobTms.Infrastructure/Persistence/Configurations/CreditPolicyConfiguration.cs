using DanmaobTms.Domain.Customers;
using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class CreditPolicyConfiguration : IEntityTypeConfiguration<CreditPolicy>
{
    public void Configure(EntityTypeBuilder<CreditPolicy> builder)
    {
        builder.ToTable("CreditPolicies");
        builder.HasKey(policy => policy.Id);
        builder.Property(policy => policy.Id).ValueGeneratedNever();
        builder.Property(policy => policy.TenantId).IsRequired();
        builder.Property(policy => policy.DefaultCreditDays).IsRequired();
        builder.HasOne<Tenant>().WithMany().HasForeignKey(policy => policy.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(policy => policy.TenantId).IsUnique();
    }
}
