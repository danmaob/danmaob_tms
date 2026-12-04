using DanmaobTms.Domain.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    public const int EntityNameMaxLength = 100;
    public const int OperationMaxLength = 20;

    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.ToTable("AuditEntries");
        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.Id).ValueGeneratedNever();
        builder.Property(entry => entry.TenantId);
        builder.Property(entry => entry.CustomerAccountId);
        builder.Property(entry => entry.UserId);
        builder.Property(entry => entry.EntityName).IsRequired().HasMaxLength(EntityNameMaxLength);
        builder.Property(entry => entry.EntityId).IsRequired();
        builder.Property(entry => entry.Operation).IsRequired().HasConversion<string>().HasMaxLength(OperationMaxLength);
        builder.Property(entry => entry.OldValues);
        builder.Property(entry => entry.NewValues);
        builder.Property(entry => entry.OccurredAt).IsRequired();
        builder.HasIndex(entry => new { entry.TenantId, entry.OccurredAt });
        builder.HasIndex(entry => new { entry.EntityName, entry.EntityId });
    }
}
