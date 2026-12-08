using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class PlatformSecurityEventConfiguration : IEntityTypeConfiguration<PlatformSecurityEvent>
{
    public const int EventTypeMaxLength = 30;

    public void Configure(EntityTypeBuilder<PlatformSecurityEvent> builder)
    {
        builder.ToTable("PlatformSecurityEvents");
        builder.HasKey(securityEvent => securityEvent.Id);
        builder.Property(securityEvent => securityEvent.Id).ValueGeneratedNever();
        builder.Property(securityEvent => securityEvent.EventType).IsRequired().HasConversion<string>().HasMaxLength(EventTypeMaxLength);
        builder.Property(securityEvent => securityEvent.PlatformAdminId);
        builder.Property(securityEvent => securityEvent.IpAddress).HasMaxLength(PlatformSecurityEvent.IpAddressMaxLength);
        builder.Property(securityEvent => securityEvent.OccurredAt).IsRequired();
        builder.HasIndex(securityEvent => new { securityEvent.PlatformAdminId, securityEvent.OccurredAt });
        builder.HasIndex(securityEvent => securityEvent.OccurredAt);
    }
}
