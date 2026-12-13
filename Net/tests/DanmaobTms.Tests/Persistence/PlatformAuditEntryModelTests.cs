using System;
using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class PlatformAuditEntryModelTests
{
    private static IEntityType FindPlatformAuditEntryType()
    {
        DbContextOptions<TmsDbContext> options = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using TmsDbContext context = new TmsDbContext(options, new UnresolvedCurrentTenant(), new SystemCurrentUser(), TimeProvider.System);
        IModel model = context.GetService<IDesignTimeModel>().Model;
        IEntityType? entityType = model.FindEntityType(typeof(PlatformAuditEntry));
        Assert.NotNull(entityType);
        return entityType;
    }

    private static IProperty FindProperty(string propertyName)
    {
        IProperty? property = FindPlatformAuditEntryType().FindProperty(propertyName);
        Assert.NotNull(property);
        return property;
    }

    [Fact]
    public void Model_PlatformAuditEntry_MapsToPlatformAuditEntriesTable()
    {
        IEntityType entityType = FindPlatformAuditEntryType();
        Assert.Equal("PlatformAuditEntries", entityType.GetTableName());
    }

    [Fact]
    public void Model_PlatformAuditEntry_HasNoTenantFilter()
    {
        IEntityType entityType = FindPlatformAuditEntryType();
        Assert.Null(entityType.FindDeclaredQueryFilter(TmsDbContext.TenantFilterName));
    }

    [Fact]
    public void Model_PlatformAuditEntry_HasNoForeignKeys()
    {
        IEntityType entityType = FindPlatformAuditEntryType();
        Assert.Empty(entityType.GetForeignKeys());
    }

    [Fact]
    public void Model_PlatformAuditEntryOperation_IsStoredAsText()
    {
        IProperty property = FindProperty(nameof(PlatformAuditEntry.Operation));
        Assert.Equal(typeof(string), property.GetProviderClrType());
        Assert.Equal(20, property.GetMaxLength());
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void Model_PlatformAuditEntryEntityName_IsRequiredWithMaxLength()
    {
        IProperty property = FindProperty(nameof(PlatformAuditEntry.EntityName));
        Assert.False(property.IsNullable);
        Assert.Equal(100, property.GetMaxLength());
    }

    [Theory]
    [InlineData("OldValues")]
    [InlineData("NewValues")]
    public void Model_PlatformAuditEntryValues_AreNullableWithoutMaxLength(string propertyName)
    {
        IProperty property = FindProperty(propertyName);
        Assert.True(property.IsNullable);
        Assert.Null(property.GetMaxLength());
    }

    [Theory]
    [InlineData("OccurredAt")]
    [InlineData("PlatformAdminId,OccurredAt")]
    public void Model_PlatformAuditEntry_HasIndex(string propertyNames)
    {
        IEntityType entityType = FindPlatformAuditEntryType();
        List<string> indexes = entityType.GetIndexes().Select(index => string.Join(",", index.Properties.Select(property => property.Name))).ToList();
        Assert.Contains(propertyNames, indexes);
    }
}
