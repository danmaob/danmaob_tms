using DanmaobTms.Domain.Branches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class DocumentSeriesConfiguration : IEntityTypeConfiguration<DocumentSeries>
{
    public const int DocumentTypeMaxLength = 20;

    public void Configure(EntityTypeBuilder<DocumentSeries> builder)
    {
        builder.ToTable("DocumentSeries");
        builder.HasKey(documentSeries => documentSeries.Id);
        builder.Property(documentSeries => documentSeries.Id).ValueGeneratedNever();
        builder.Property(documentSeries => documentSeries.TenantId).IsRequired();
        builder.Property(documentSeries => documentSeries.BranchId).IsRequired();
        builder.Property(documentSeries => documentSeries.DocumentType).IsRequired().HasConversion<string>().HasMaxLength(DocumentTypeMaxLength);
        builder.Property(documentSeries => documentSeries.Series).IsRequired().HasMaxLength(BranchRules.SeriesMaxLength);
        builder.Property(documentSeries => documentSeries.NextFolio).IsRequired().IsConcurrencyToken();
        builder.HasOne<Branch>().WithMany().HasForeignKey(documentSeries => new { documentSeries.BranchId, documentSeries.TenantId }).HasPrincipalKey(branch => new { branch.Id, branch.TenantId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(documentSeries => new { documentSeries.BranchId, documentSeries.DocumentType }).IsUnique();
        builder.HasIndex(documentSeries => new { documentSeries.TenantId, documentSeries.DocumentType, documentSeries.Series }).IsUnique();
    }
}
