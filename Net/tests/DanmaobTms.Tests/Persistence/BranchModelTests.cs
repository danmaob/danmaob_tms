using System;
using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class BranchModelTests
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
    [InlineData(typeof(Branch), "Branches")]
    [InlineData(typeof(DocumentSeries), "DocumentSeries")]
    public void Model_BranchEntity_MapsToItsTable(Type entityClrType, string tableName)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Equal(tableName, entityType.GetTableName());
    }

    [Fact]
    public void Model_Branch_HasTenantAlternateKey()
    {
        IEntityType entityType = FindEntityType(typeof(Branch));
        Assert.Contains(entityType.GetKeys(), key => key.IsPrimaryKey() == false && JoinNames(key.Properties) == "Id,TenantId");
    }

    [Theory]
    [InlineData(typeof(Branch), typeof(Tenant), "TenantId", "Id")]
    [InlineData(typeof(DocumentSeries), typeof(Branch), "BranchId,TenantId", "Id,TenantId")]
    public void Model_Relationship_PointsToItsPrincipal(Type dependentClrType, Type principalClrType, string foreignKeyNames, string principalKeyNames)
    {
        IEntityType entityType = FindEntityType(dependentClrType);
        Assert.Contains(entityType.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == principalClrType && JoinNames(foreignKey.Properties) == foreignKeyNames && JoinNames(foreignKey.PrincipalKey.Properties) == principalKeyNames && foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
    }

    [Theory]
    [InlineData(typeof(Branch), "TenantId,Name", "[IsActive] = 1")]
    [InlineData(typeof(Branch), "TenantId", "[IsMain] = 1")]
    [InlineData(typeof(DocumentSeries), "BranchId,DocumentType", null)]
    [InlineData(typeof(DocumentSeries), "TenantId,DocumentType,Series", null)]
    public void Model_UniqueIndex_HasItsFilter(Type entityClrType, string propertyNames, string? filter)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        IIndex index = entityType.GetIndexes().Single(candidate => JoinNames(candidate.Properties) == propertyNames);
        Assert.True(index.IsUnique);
        Assert.Equal(filter, index.GetFilter());
    }

    [Theory]
    [InlineData("Name", 100, false)]
    [InlineData("PostalCode", 5, false)]
    [InlineData("Street", 100, true)]
    [InlineData("ExteriorNumber", 30, true)]
    [InlineData("InteriorNumber", 30, true)]
    [InlineData("Neighborhood", 100, true)]
    [InlineData("Municipality", 100, true)]
    [InlineData("State", 100, true)]
    public void Model_BranchText_HasItsMaxLength(string propertyName, int maxLength, bool isNullable)
    {
        IEntityType entityType = FindEntityType(typeof(Branch));
        IProperty? property = entityType.FindProperty(propertyName);
        Assert.NotNull(property);
        Assert.Equal(maxLength, property.GetMaxLength());
        Assert.Equal(isNullable, property.IsNullable);
    }

    [Fact]
    public void Model_DocumentType_IsStoredAsText()
    {
        IEntityType entityType = FindEntityType(typeof(DocumentSeries));
        IProperty? property = entityType.FindProperty(nameof(DocumentSeries.DocumentType));
        Assert.NotNull(property);
        Assert.Equal(typeof(string), property.GetProviderClrType());
        Assert.Equal(20, property.GetMaxLength());
    }

    [Fact]
    public void Model_NextFolio_IsAConcurrencyToken()
    {
        IEntityType entityType = FindEntityType(typeof(DocumentSeries));
        IProperty? property = entityType.FindProperty(nameof(DocumentSeries.NextFolio));
        Assert.NotNull(property);
        Assert.True(property.IsConcurrencyToken);
        Assert.False(property.IsNullable);
    }
}
