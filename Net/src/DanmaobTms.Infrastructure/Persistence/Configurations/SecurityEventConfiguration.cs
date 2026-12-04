using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class SecurityEventConfiguration : IEntityTypeConfiguration<SecurityEvent>
{
    public const int EventTypeMaxLength = 30;
    public void Configure(EntityTypeBuilder<SecurityEvent> builder)
    {
        builder.ToTable("SecurityEvents");
        builder.HasKey(securityEvent => securityEvent.Id);
        builder.Property(securityEvent => securityEvent.Id).ValueGeneratedNever();
        builder.Property(securityEvent => securityEvent.EventType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(EventTypeMaxLength);
        builder.Property(securityEvent => securityEvent.UserId);
        builder.Property(securityEvent => securityEvent.TenantId);
        builder.Property(securityEvent => securityEvent.IpAddress).HasMaxLength(SecurityEvent.IpAddressMaxLength);
        builder.Property(securityEvent => securityEvent.OccurredAt).IsRequired();
        builder.HasIndex(securityEvent => new { securityEvent.UserId, securityEvent.OccurredAt });
        builder.HasIndex(securityEvent => new { securityEvent.TenantId, securityEvent.OccurredAt });
    }
}
