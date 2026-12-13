using DanmaobTms.Domain.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class PlatformAuditEntryConfiguration : IEntityTypeConfiguration<PlatformAuditEntry>
{
    public const int OperationMaxLength = 20;

    public void Configure(EntityTypeBuilder<PlatformAuditEntry> builder)
    {
        builder.ToTable("PlatformAuditEntries");
        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.Id).ValueGeneratedNever();
        builder.Property(entry => entry.PlatformAdminId).IsRequired();
        builder.Property(entry => entry.EntityName).IsRequired().HasMaxLength(PlatformAuditEntry.EntityNameMaxLength);
        builder.Property(entry => entry.EntityId).IsRequired();
        builder.Property(entry => entry.Operation).IsRequired().HasConversion<string>().HasMaxLength(OperationMaxLength);
        builder.Property(entry => entry.OldValues);
        builder.Property(entry => entry.NewValues);
        builder.Property(entry => entry.OccurredAt).IsRequired();
        builder.HasIndex(entry => entry.OccurredAt);
        builder.HasIndex(entry => new { entry.PlatformAdminId, entry.OccurredAt });
    }
}
