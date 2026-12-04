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

public sealed class AuditEntryModelTests
{
    private static IEntityType FindAuditEntryType()
    {
        DbContextOptions<TmsDbContext> options = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using TmsDbContext context = new TmsDbContext(options, new UnresolvedCurrentTenant(), new SystemCurrentUser(), TimeProvider.System);
        IModel model = context.GetService<IDesignTimeModel>().Model;
        IEntityType? entityType = model.FindEntityType(typeof(AuditEntry));
        Assert.NotNull(entityType);
        return entityType;
    }

    private static IProperty FindProperty(string propertyName)
    {
        IProperty? property = FindAuditEntryType().FindProperty(propertyName);
        Assert.NotNull(property);
        return property;
    }

    [Fact]
    public void Model_AuditEntry_MapsToAuditEntriesTable()
    {
        IEntityType entityType = FindAuditEntryType();
        Assert.Equal("AuditEntries", entityType.GetTableName());
    }

    [Fact]
    public void Model_AuditEntry_HasNoTenantFilter()
    {
        IEntityType entityType = FindAuditEntryType();
        Assert.Null(entityType.FindDeclaredQueryFilter(TmsDbContext.TenantFilterName));
    }

    [Fact]
    public void Model_AuditEntry_HasNoForeignKeys()
    {
        IEntityType entityType = FindAuditEntryType();
        Assert.Empty(entityType.GetForeignKeys());
    }

    [Fact]
    public void Model_AuditEntryOperation_IsStoredAsText()
    {
        IProperty property = FindProperty(nameof(AuditEntry.Operation));
        Assert.Equal(typeof(string), property.GetProviderClrType());
        Assert.Equal(20, property.GetMaxLength());
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void Model_AuditEntryEntityName_IsRequiredWithMaxLength()
    {
        IProperty property = FindProperty(nameof(AuditEntry.EntityName));
        Assert.False(property.IsNullable);
        Assert.Equal(100, property.GetMaxLength());
    }

    [Theory]
    [InlineData("TenantId")]
    [InlineData("CustomerAccountId")]
    [InlineData("UserId")]
    [InlineData("OldValues")]
    [InlineData("NewValues")]
    public void Model_AuditEntryOptionalProperty_IsNullable(string propertyName)
    {
        IProperty property = FindProperty(propertyName);
        Assert.True(property.IsNullable);
    }

    [Theory]
    [InlineData("OldValues")]
    [InlineData("NewValues")]
    public void Model_AuditEntryValues_HaveNoMaxLength(string propertyName)
    {
        IProperty property = FindProperty(propertyName);
        Assert.Null(property.GetMaxLength());
    }

    [Theory]
    [InlineData("TenantId,OccurredAt")]
    [InlineData("EntityName,EntityId")]
    public void Model_AuditEntry_HasIndex(string propertyNames)
    {
        IEntityType entityType = FindAuditEntryType();
        List<string> indexes = entityType.GetIndexes().Select(index => string.Join(",", index.Properties.Select(property => property.Name))).ToList();
        Assert.Contains(propertyNames, indexes);
    }
}
