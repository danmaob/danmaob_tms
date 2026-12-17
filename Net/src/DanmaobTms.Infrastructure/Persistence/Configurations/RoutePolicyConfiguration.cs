using DanmaobTms.Domain.Identity;
using DanmaobTms.Domain.Routes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class RoutePolicyConfiguration : IEntityTypeConfiguration<RoutePolicy>
{
    public void Configure(EntityTypeBuilder<RoutePolicy> builder)
    {
        builder.ToTable("RoutePolicies");
        builder.HasKey(policy => policy.Id);
        builder.Property(policy => policy.Id).ValueGeneratedNever();
        builder.Property(policy => policy.TenantId).IsRequired();
        builder.Property(policy => policy.MaxStops).IsRequired();
        builder.HasOne<Tenant>().WithMany().HasForeignKey(policy => policy.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(policy => policy.TenantId).IsUnique();
    }
}
