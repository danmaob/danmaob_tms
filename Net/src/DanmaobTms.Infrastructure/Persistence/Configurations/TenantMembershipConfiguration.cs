using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DanmaobTms.Domain.Identity;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class TenantMembershipConfiguration : IEntityTypeConfiguration<TenantMembership>
{
    public void Configure(EntityTypeBuilder<TenantMembership> builder)
    {
        builder.ToTable("TenantMemberships");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        builder.Property(t => t.TenantId).IsRequired();
        builder.Property(t => t.CustomerAccountId).IsRequired();
        builder.Property(t => t.UserId).IsRequired();
        builder.Property(t => t.IsActive).IsRequired();
        builder.HasAlternateKey(t => new { t.Id, t.TenantId });
        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(t => new { t.TenantId, t.CustomerAccountId })
            .HasPrincipalKey(tenant => new { tenant.Id, tenant.CustomerAccountId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(t => new { t.UserId, t.CustomerAccountId })
            .HasPrincipalKey(user => new { user.Id, user.CustomerAccountId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(t => new { t.TenantId, t.UserId }).IsUnique();
    }
}
