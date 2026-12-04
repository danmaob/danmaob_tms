using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public const int ClientTypeMaxLength = 20;
    public const int TokenHashMaxLength = 64;
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");
        builder.HasKey(token => token.Id);
        builder.Property(token => token.Id).ValueGeneratedNever();
        builder.Property(token => token.UserId).IsRequired();
        builder.Property(token => token.TenantId).IsRequired();
        builder.Property(token => token.ClientType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(ClientTypeMaxLength);
        builder.Property(token => token.FamilyId).IsRequired();
        builder.Property(token => token.TokenHash)
            .IsRequired()
            .HasMaxLength(TokenHashMaxLength);
        builder.Property(token => token.CreatedAt).IsRequired();
        builder.Property(token => token.ExpiresAt).IsRequired();
        builder.Property(token => token.RevokedAt);
        builder.Property(token => token.ReplacedByTokenId);
        builder.HasIndex(token => token.TokenHash).IsUnique();
        builder.HasIndex(token => token.FamilyId);
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(token => token.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(token => token.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
