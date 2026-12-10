using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable("RolePermissions");
        builder.HasKey(rolePermission => rolePermission.Id);
        builder.Property(rolePermission => rolePermission.Id).ValueGeneratedNever();
        builder.Property(rolePermission => rolePermission.TenantId).IsRequired();
        builder.Property(rolePermission => rolePermission.RoleId).IsRequired();
        builder.Property(rolePermission => rolePermission.Permission).IsRequired().HasMaxLength(RolePermission.PermissionMaxLength);
        builder.HasOne<Role>().WithMany().HasForeignKey(rolePermission => new { rolePermission.RoleId, rolePermission.TenantId }).HasPrincipalKey(role => new { role.Id, role.TenantId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(rolePermission => new { rolePermission.RoleId, rolePermission.Permission }).IsUnique();
    }
}
