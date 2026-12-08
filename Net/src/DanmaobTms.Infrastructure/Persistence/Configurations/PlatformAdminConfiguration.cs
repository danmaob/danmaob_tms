using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class PlatformAdminConfiguration : IEntityTypeConfiguration<PlatformAdmin>
{
    public const int EmailMaxLength = 256;
    public const int PasswordHashMaxLength = 256;

    public void Configure(EntityTypeBuilder<PlatformAdmin> builder)
    {
        builder.ToTable("PlatformAdmins");
        builder.HasKey(admin => admin.Id);
        builder.Property(admin => admin.Id).ValueGeneratedNever();
        builder.Property(admin => admin.Email).IsRequired().HasMaxLength(EmailMaxLength);
        builder.Property(admin => admin.IsActive).IsRequired();
        builder.Property(admin => admin.PasswordHash).HasMaxLength(PasswordHashMaxLength);
        builder.Property(admin => admin.FailedLoginCount).IsRequired();
        builder.Property(admin => admin.LockoutEndsAt);
        builder.HasIndex(admin => admin.Email).IsUnique();
    }
}
