using DanmaobTms.Domain.Identity;
using DanmaobTms.Domain.Routes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class RouteConfiguration : IEntityTypeConfiguration<Route>
{
    public const string ActiveNameFilter = "[IsActive] = 1";

    public void Configure(EntityTypeBuilder<Route> builder)
    {
        builder.ToTable("Routes");
        builder.HasKey(route => route.Id);
        builder.Property(route => route.Id).ValueGeneratedNever();
        builder.Property(route => route.TenantId).IsRequired();
        builder.Property(route => route.Name).IsRequired().HasMaxLength(RouteRules.NameMaxLength);
        builder.Property(route => route.Origin).IsRequired().HasMaxLength(RouteRules.PlaceMaxLength);
        builder.Property(route => route.Destination).IsRequired().HasMaxLength(RouteRules.PlaceMaxLength);
        builder.Property(route => route.DistanceKm);
        builder.Property(route => route.DestinationTravelMinutes).IsRequired();
        builder.Property(route => route.IsActive).IsRequired();
        builder.HasAlternateKey(route => new { route.Id, route.TenantId });
        builder.HasOne<Tenant>().WithMany().HasForeignKey(route => route.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(route => new { route.TenantId, route.Name }).IsUnique().HasFilter(ActiveNameFilter);
    }
}
