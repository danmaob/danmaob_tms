using DanmaobTms.Domain.Documents;
using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class ExpiryPolicyConfiguration : IEntityTypeConfiguration<ExpiryPolicy>
{
    public void Configure(EntityTypeBuilder<ExpiryPolicy> builder)
    {
        builder.ToTable("ExpiryPolicies");
        builder.HasKey(policy => policy.Id);
        builder.Property(policy => policy.Id).ValueGeneratedNever();
        builder.Property(policy => policy.TenantId).IsRequired();
        builder.Property(policy => policy.DocumentType).IsRequired().HasConversion<string>().HasMaxLength(ExpiringDocumentRules.CodeMaxLength);
        builder.Property(policy => policy.ExpiringSoonDays).IsRequired();
        builder.Property(policy => policy.UrgentDays).IsRequired();
        builder.Property(policy => policy.DispatchRule).IsRequired().HasConversion<string>().HasMaxLength(ExpiringDocumentRules.CodeMaxLength);
        builder.HasOne<Tenant>().WithMany().HasForeignKey(policy => policy.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(policy => new { policy.TenantId, policy.DocumentType }).IsUnique();
    }
}
