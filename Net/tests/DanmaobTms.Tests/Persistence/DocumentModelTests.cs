using System;
using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Domain.Documents;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class DocumentModelTests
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
    [InlineData(typeof(ExpiringDocument), "ExpiringDocuments")]
    [InlineData(typeof(ExpiryPolicy), "ExpiryPolicies")]
    public void Model_DocumentEntity_MapsToItsTable(Type entityClrType, string tableName)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Equal(tableName, entityType.GetTableName());
    }

    [Theory]
    [InlineData(typeof(ExpiringDocument))]
    [InlineData(typeof(ExpiryPolicy))]
    public void Model_Relationship_PointsToTheTenant(Type entityClrType)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Contains(entityType.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Tenant) && JoinNames(foreignKey.Properties) == "TenantId" && JoinNames(foreignKey.PrincipalKey.Properties) == "Id" && foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
    }

    [Theory]
    [InlineData(typeof(ExpiringDocument), "TenantId,OwnerKind,OwnerId,DocumentType", "[IsCurrent] = 1")]
    [InlineData(typeof(ExpiryPolicy), "TenantId,DocumentType", null)]
    public void Model_UniqueIndex_HasItsFilter(Type entityClrType, string propertyNames, string? filter)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        IIndex index = entityType.GetIndexes().Single(candidate => JoinNames(candidate.Properties) == propertyNames);
        Assert.True(index.IsUnique);
        Assert.Equal(filter, index.GetFilter());
    }

    [Fact]
    public void Model_ExpiringDocument_HasAnIndexByExpiry()
    {
        IEntityType entityType = FindEntityType(typeof(ExpiringDocument));
        IIndex index = entityType.GetIndexes().Single(candidate => JoinNames(candidate.Properties) == "TenantId,ExpiresOn");
        Assert.False(index.IsUnique);
    }

    [Theory]
    [InlineData(typeof(ExpiringDocument), "OwnerKind")]
    [InlineData(typeof(ExpiringDocument), "DocumentType")]
    [InlineData(typeof(ExpiryPolicy), "DocumentType")]
    [InlineData(typeof(ExpiryPolicy), "DispatchRule")]
    public void Model_Code_IsStoredAsText(Type entityClrType, string propertyName)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        IProperty? property = entityType.FindProperty(propertyName);
        Assert.NotNull(property);
        Assert.Equal(typeof(string), property.GetProviderClrType());
        Assert.Equal(30, property.GetMaxLength());
        Assert.False(property.IsNullable);
    }

    [Theory]
    [InlineData("Number", 50, false)]
    [InlineData("Issuer", 100, true)]
    public void Model_DocumentText_HasItsMaxLength(string propertyName, int maxLength, bool isNullable)
    {
        IEntityType entityType = FindEntityType(typeof(ExpiringDocument));
        IProperty? property = entityType.FindProperty(propertyName);
        Assert.NotNull(property);
        Assert.Equal(maxLength, property.GetMaxLength());
        Assert.Equal(isNullable, property.IsNullable);
    }

    [Fact]
    public void Model_DocumentDates_AreDatesWithoutTime()
    {
        IEntityType entityType = FindEntityType(typeof(ExpiringDocument));
        IProperty? issuedOn = entityType.FindProperty(nameof(ExpiringDocument.IssuedOn));
        IProperty? expiresOn = entityType.FindProperty(nameof(ExpiringDocument.ExpiresOn));
        Assert.NotNull(issuedOn);
        Assert.NotNull(expiresOn);
        Assert.Equal(typeof(DateOnly?), issuedOn.ClrType);
        Assert.True(issuedOn.IsNullable);
        Assert.Equal(typeof(DateOnly), expiresOn.ClrType);
        Assert.False(expiresOn.IsNullable);
    }
}
