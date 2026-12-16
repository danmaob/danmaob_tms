using DanmaobTms.Domain.Documents;
using DanmaobTms.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class ExpiringDocumentConfiguration : IEntityTypeConfiguration<ExpiringDocument>
{
    public void Configure(EntityTypeBuilder<ExpiringDocument> builder)
    {
        builder.ToTable("ExpiringDocuments");
        builder.HasKey(document => document.Id);
        builder.Property(document => document.Id).ValueGeneratedNever();
        builder.Property(document => document.TenantId).IsRequired();
        builder.Property(document => document.OwnerKind).IsRequired().HasConversion<string>().HasMaxLength(ExpiringDocumentRules.CodeMaxLength);
        builder.Property(document => document.OwnerId).IsRequired();
        builder.Property(document => document.DocumentType).IsRequired().HasConversion<string>().HasMaxLength(ExpiringDocumentRules.CodeMaxLength);
        builder.Property(document => document.Number).IsRequired().HasMaxLength(ExpiringDocumentRules.NumberMaxLength);
        builder.Property(document => document.Issuer).HasMaxLength(ExpiringDocumentRules.IssuerMaxLength);
        builder.Property(document => document.IssuedOn);
        builder.Property(document => document.ExpiresOn).IsRequired();
        builder.Property(document => document.IsCurrent).IsRequired();
        builder.HasOne<Tenant>().WithMany().HasForeignKey(document => document.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(document => new { document.TenantId, document.OwnerKind, document.OwnerId, document.DocumentType }).IsUnique().HasFilter("[IsCurrent] = 1");
        builder.HasIndex(document => new { document.TenantId, document.ExpiresOn });
    }
}
