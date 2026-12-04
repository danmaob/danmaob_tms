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

public sealed class SessionModelTests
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
    [InlineData(typeof(RefreshToken), "RefreshTokens")]
    [InlineData(typeof(SecurityEvent), "SecurityEvents")]
    public void Model_SessionEntity_MapsToItsTable(Type entityClrType, string tableName)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Equal(tableName, entityType.GetTableName());
    }

    [Theory]
    [InlineData(typeof(RefreshToken))]
    [InlineData(typeof(SecurityEvent))]
    public void Model_SessionEntity_HasNoTenantFilter(Type entityClrType)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Null(entityType.FindDeclaredQueryFilter(TmsDbContext.TenantFilterName));
    }

    [Fact]
    public void Model_RefreshTokenHash_IsUniqueWithMaxLength()
    {
        IEntityType entityType = FindEntityType(typeof(RefreshToken));
        IIndex index = entityType.GetIndexes().Single(candidate => candidate.Properties.Count == 1 && candidate.Properties[0].Name == nameof(RefreshToken.TokenHash));
        IProperty property = FindProperty(typeof(RefreshToken), nameof(RefreshToken.TokenHash));
        Assert.True(index.IsUnique);
        Assert.Equal(64, property.GetMaxLength());
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void Model_RefreshTokenFamily_HasIndex()
    {
        IEntityType entityType = FindEntityType(typeof(RefreshToken));
        Assert.Contains(entityType.GetIndexes(), index => index.Properties.Count == 1 && index.Properties[0].Name == nameof(RefreshToken.FamilyId));
    }

    [Theory]
    [InlineData(typeof(RefreshToken), "ClientType", 20)]
    [InlineData(typeof(SecurityEvent), "EventType", 30)]
    public void Model_EnumProperty_IsStoredAsText(Type entityClrType, string propertyName, int maxLength)
    {
        IProperty property = FindProperty(entityClrType, propertyName);
        Assert.Equal(typeof(string), property.GetProviderClrType());
        Assert.Equal(maxLength, property.GetMaxLength());
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void Model_SecurityEvent_HasNoForeignKeys()
    {
        IEntityType entityType = FindEntityType(typeof(SecurityEvent));
        Assert.Empty(entityType.GetForeignKeys());
    }

    [Theory]
    [InlineData("UserId,OccurredAt")]
    [InlineData("TenantId,OccurredAt")]
    public void Model_SecurityEvent_HasIndex(string propertyNames)
    {
        IEntityType entityType = FindEntityType(typeof(SecurityEvent));
        List<string> indexes = entityType.GetIndexes().Select(index => string.Join(",", index.Properties.Select(property => property.Name))).ToList();
        Assert.Contains(propertyNames, indexes);
    }

    [Fact]
    public void Model_SecurityEventIpAddress_IsOptionalWithMaxLength()
    {
        IProperty property = FindProperty(typeof(SecurityEvent), nameof(SecurityEvent.IpAddress));
        Assert.True(property.IsNullable);
        Assert.Equal(45, property.GetMaxLength());
    }

    [Fact]
    public void Model_UserPasswordHash_IsOptionalWithMaxLength()
    {
        IProperty property = FindProperty(typeof(User), nameof(User.PasswordHash));
        Assert.True(property.IsNullable);
        Assert.Equal(256, property.GetMaxLength());
    }

    [Fact]
    public void Model_UserFailedLoginCount_IsRequired()
    {
        IProperty property = FindProperty(typeof(User), nameof(User.FailedLoginCount));
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void Model_UserLockoutEndsAt_IsOptional()
    {
        IProperty property = FindProperty(typeof(User), nameof(User.LockoutEndsAt));
        Assert.True(property.IsNullable);
    }
}
