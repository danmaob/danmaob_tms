using System;
using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class PlatformIdentityModelTests
{
    private static IEntityType FindEntityType(Type entityClrType)
    {
        DbContextOptions<TmsDbContext> options = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using TmsDbContext context = new TmsDbContext(options, new UnresolvedCurrentTenant(), new SystemCurrentUser(), TimeProvider.System);
        IModel model = context.GetService<IDesignTimeModel>().Model;
        IEntityType? entityType = model.FindEntityType(entityClrType);
        Assert.NotNull(entityType);
        return entityType;
    }

    private static IProperty FindProperty(Type entityClrType, string propertyName)
    {
        IProperty? property = FindEntityType(entityClrType).FindProperty(propertyName);
        Assert.NotNull(property);
        return property;
    }

    [Theory]
    [InlineData(typeof(PlatformAdmin), "PlatformAdmins")]
    [InlineData(typeof(PlatformSecurityEvent), "PlatformSecurityEvents")]
    public void Model_PlatformEntity_MapsToItsTable(Type entityClrType, string tableName)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Equal(tableName, entityType.GetTableName());
    }

    [Theory]
    [InlineData(typeof(PlatformAdmin))]
    [InlineData(typeof(PlatformSecurityEvent))]
    public void Model_PlatformEntity_HasNoTenantFilter(Type entityClrType)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Null(entityType.FindDeclaredQueryFilter(TmsDbContext.TenantFilterName));
    }

    [Theory]
    [InlineData(typeof(PlatformAdmin))]
    [InlineData(typeof(PlatformSecurityEvent))]
    public void Model_PlatformEntity_HasNoForeignKeys(Type entityClrType)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Empty(entityType.GetForeignKeys());
    }

    [Fact]
    public void Model_PlatformAdminEmail_IsUniqueWithMaxLength()
    {
        IEntityType entityType = FindEntityType(typeof(PlatformAdmin));
        IIndex index = entityType.GetIndexes().Single(candidate => candidate.Properties.Count == 1 && candidate.Properties[0].Name == nameof(PlatformAdmin.Email));
        IProperty property = FindProperty(typeof(PlatformAdmin), nameof(PlatformAdmin.Email));
        Assert.True(index.IsUnique);
        Assert.Equal(256, property.GetMaxLength());
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void Model_PlatformAdminPasswordHash_IsOptionalWithMaxLength()
    {
        IProperty property = FindProperty(typeof(PlatformAdmin), nameof(PlatformAdmin.PasswordHash));
        Assert.True(property.IsNullable);
        Assert.Equal(256, property.GetMaxLength());
    }

    [Fact]
    public void Model_PlatformSecurityEventType_IsStoredAsText()
    {
        IProperty property = FindProperty(typeof(PlatformSecurityEvent), nameof(PlatformSecurityEvent.EventType));
        Assert.Equal(typeof(string), property.GetProviderClrType());
        Assert.Equal(30, property.GetMaxLength());
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void Model_PlatformSecurityEventIpAddress_IsOptionalWithMaxLength()
    {
        IProperty property = FindProperty(typeof(PlatformSecurityEvent), nameof(PlatformSecurityEvent.IpAddress));
        Assert.True(property.IsNullable);
        Assert.Equal(45, property.GetMaxLength());
    }

    [Theory]
    [InlineData("PlatformAdminId,OccurredAt")]
    [InlineData("OccurredAt")]
    public void Model_PlatformSecurityEvent_HasIndex(string propertyNames)
    {
        IEntityType entityType = FindEntityType(typeof(PlatformSecurityEvent));
        List<string> indexes = entityType.GetIndexes().Select(index => string.Join(",", index.Properties.Select(property => property.Name))).ToList();
        Assert.Contains(propertyNames, indexes);
        Assert.Equal(2, indexes.Count);
    }
}
