using DanmaobTms.Domain.Routes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class RouteStopConfiguration : IEntityTypeConfiguration<RouteStop>
{
    public void Configure(EntityTypeBuilder<RouteStop> builder)
    {
        builder.ToTable("RouteStops");
        builder.HasKey(stop => stop.Id);
        builder.Property(stop => stop.Id).ValueGeneratedNever();
        builder.Property(stop => stop.TenantId).IsRequired();
        builder.Property(stop => stop.RouteId).IsRequired();
        builder.Property(stop => stop.Position).IsRequired();
        builder.Property(stop => stop.Name).IsRequired().HasMaxLength(RouteRules.StopNameMaxLength);
        builder.Property(stop => stop.TravelMinutes).IsRequired();
        builder.Property(stop => stop.DwellMinutes).IsRequired();
        builder.HasOne<Route>().WithMany().HasForeignKey(stop => new { stop.RouteId, stop.TenantId }).HasPrincipalKey(route => new { route.Id, route.TenantId }).OnDelete(DeleteBehavior.Restrict);
    }
}
