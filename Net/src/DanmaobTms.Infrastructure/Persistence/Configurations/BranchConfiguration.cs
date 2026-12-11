using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches");
        builder.HasKey(branch => branch.Id);
        builder.Property(branch => branch.Id).ValueGeneratedNever();
        builder.Property(branch => branch.TenantId).IsRequired();
        builder.Property(branch => branch.Name).IsRequired().HasMaxLength(BranchRules.NameMaxLength);
        builder.Property(branch => branch.IsMain).IsRequired();
        builder.Property(branch => branch.PostalCode).IsRequired().HasMaxLength(5);
        builder.Property(branch => branch.Street).HasMaxLength(BranchRules.AddressMaxLength);
        builder.Property(branch => branch.ExteriorNumber).HasMaxLength(BranchRules.NumberMaxLength);
        builder.Property(branch => branch.InteriorNumber).HasMaxLength(BranchRules.NumberMaxLength);
        builder.Property(branch => branch.Neighborhood).HasMaxLength(BranchRules.AddressMaxLength);
        builder.Property(branch => branch.Municipality).HasMaxLength(BranchRules.AddressMaxLength);
        builder.Property(branch => branch.State).HasMaxLength(BranchRules.AddressMaxLength);
        builder.Property(branch => branch.IsActive).IsRequired();
        builder.HasAlternateKey(branch => new { branch.Id, branch.TenantId });
        builder.HasOne<Tenant>().WithMany().HasForeignKey(branch => branch.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(branch => new { branch.TenantId, branch.Name }).IsUnique().HasFilter("[IsActive] = 1");
        builder.HasIndex(branch => branch.TenantId).IsUnique().HasFilter("[IsMain] = 1");
    }
}
