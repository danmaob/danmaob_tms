using System;
using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Domain.Routes;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class RouteModelTests
{
    private static string JoinNames(IReadOnlyList<IProperty> properties)
    {
        return string.Join(",", properties.Select(property => property.Name));
    }

    private static IEntityType FindEntityType(Type entityClrType)
    {
        DbContextOptions<TmsDbContext> options = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using TmsDbContext context = new TmsDbContext(options, new UnresolvedCurrentTenant(), new SystemCurrentUser(), TimeProvider.System);
        IModel model = context.GetService<IDesignTimeModel>().Model;
        IEntityType? entityType = model.FindEntityType(entityClrType);
        Assert.NotNull(entityType);
        return entityType;
    }

    [Theory]
    [InlineData(typeof(Route), "Routes")]
    [InlineData(typeof(RouteStop), "RouteStops")]
    [InlineData(typeof(RoutePolicy), "RoutePolicies")]
    public void Model_RouteEntity_MapsToItsTable(Type entityClrType, string tableName)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Equal(tableName, entityType.GetTableName());
    }

    [Theory]
    [InlineData(typeof(Route))]
    [InlineData(typeof(RoutePolicy))]
    public void Model_Relationship_PointsToTheTenant(Type entityClrType)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Contains(entityType.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Tenant) && JoinNames(foreignKey.Properties) == "TenantId" && JoinNames(foreignKey.PrincipalKey.Properties) == "Id" && foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
    }

    [Fact]
    public void Model_Relationship_PointsToTheRouteOfTheSameCompany()
    {
        IEntityType entityType = FindEntityType(typeof(RouteStop));
        Assert.Contains(entityType.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Route) && JoinNames(foreignKey.Properties) == "RouteId,TenantId" && JoinNames(foreignKey.PrincipalKey.Properties) == "Id,TenantId" && foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
    }

    [Fact]
    public void Model_Route_HasAUniqueNameAmongTheActiveRoutes()
    {
        IEntityType entityType = FindEntityType(typeof(Route));
        IIndex index = entityType.GetIndexes().Single(candidate => JoinNames(candidate.Properties) == "TenantId,Name");
        Assert.True(index.IsUnique);
        Assert.Equal("[IsActive] = 1", index.GetFilter());
    }

    [Fact]
    public void Model_RoutePolicy_IsUniquePerCompany()
    {
        IEntityType entityType = FindEntityType(typeof(RoutePolicy));
        IIndex index = entityType.GetIndexes().Single(candidate => JoinNames(candidate.Properties) == "TenantId");
        Assert.True(index.IsUnique);
        Assert.Null(index.GetFilter());
    }

    [Theory]
    [InlineData("Name", 100)]
    [InlineData("Origin", 100)]
    [InlineData("Destination", 100)]
    public void Model_RouteText_HasItsMaxLength(string propertyName, int maxLength)
    {
        IEntityType entityType = FindEntityType(typeof(Route));
        IProperty? property = entityType.FindProperty(propertyName);
        Assert.NotNull(property);
        Assert.Equal(maxLength, property.GetMaxLength());
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void Model_RouteDistance_IsOptional()
    {
        IEntityType entityType = FindEntityType(typeof(Route));
        IProperty? property = entityType.FindProperty("DistanceKm");
        Assert.NotNull(property);
        Assert.True(property.IsNullable);
    }

    [Fact]
    public void Model_StopName_HasItsMaxLength()
    {
        IEntityType entityType = FindEntityType(typeof(RouteStop));
        IProperty? property = entityType.FindProperty("Name");
        Assert.NotNull(property);
        Assert.Equal(100, property.GetMaxLength());
        Assert.False(property.IsNullable);
    }
}
