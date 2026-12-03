using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DanmaobTms.Domain.Identity;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class MembershipRoleConfiguration : IEntityTypeConfiguration<MembershipRole>
{
    public void Configure(EntityTypeBuilder<MembershipRole> builder)
    {
        builder.ToTable("MembershipRoles");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Property(a => a.TenantId).IsRequired();
        builder.Property(a => a.MembershipId).IsRequired();
        builder.Property(a => a.RoleId).IsRequired();
        builder.HasOne<TenantMembership>()
            .WithMany()
            .HasForeignKey(a => new { a.MembershipId, a.TenantId })
            .HasPrincipalKey(membership => new { membership.Id, membership.TenantId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Role>()
            .WithMany()
            .HasForeignKey(a => new { a.RoleId, a.TenantId })
            .HasPrincipalKey(role => new { role.Id, role.TenantId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(a => new { a.MembershipId, a.RoleId }).IsUnique();
    }
}
