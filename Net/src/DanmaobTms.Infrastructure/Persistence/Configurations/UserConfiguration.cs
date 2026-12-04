using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(user => user.Id);
        builder.Property(user => user.Id).ValueGeneratedNever();
        builder.Property(user => user.CustomerAccountId).IsRequired();
        builder.Property(user => user.Email).IsRequired().HasMaxLength(256);
        builder.Property(user => user.DisplayName).IsRequired().HasMaxLength(200);
        builder.Property(user => user.IsActive).IsRequired();
        builder.Property(user => user.PasswordHash).HasMaxLength(256);
        builder.Property(user => user.FailedLoginCount).IsRequired();
        builder.Property(user => user.LockoutEndsAt);
        builder.HasAlternateKey(user => new { user.Id, user.CustomerAccountId });
        builder.HasOne<CustomerAccount>()
            .WithMany()
            .HasForeignKey(user => user.CustomerAccountId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(user => user.Email)
            .IsUnique();
    }
}
