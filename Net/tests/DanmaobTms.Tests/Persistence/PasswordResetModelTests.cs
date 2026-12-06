using System;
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

public sealed class PasswordResetModelTests
{
    private static IEntityType FindEntityType()
    {
        DbContextOptions<TmsDbContext> options = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using TmsDbContext context = new TmsDbContext(options, new UnresolvedCurrentTenant(), new SystemCurrentUser(), TimeProvider.System);
        IModel model = context.GetService<IDesignTimeModel>().Model;
        IEntityType? entityType = model.FindEntityType(typeof(PasswordResetToken));
        Assert.NotNull(entityType);
        return entityType;
    }

    [Fact]
    public void Model_PasswordResetToken_MapsToItsTable()
    {
        IEntityType entityType = FindEntityType();
        Assert.Equal("PasswordResetTokens", entityType.GetTableName());
    }

    [Fact]
    public void Model_PasswordResetToken_HasNoTenantFilter()
    {
        IEntityType entityType = FindEntityType();
        Assert.Null(entityType.FindDeclaredQueryFilter(TmsDbContext.TenantFilterName));
    }

    [Fact]
    public void Model_PasswordResetTokenHash_IsUniqueWithMaxLength()
    {
        IEntityType entityType = FindEntityType();
        IIndex index = entityType.GetIndexes().Single(candidate => candidate.Properties.Count == 1 && candidate.Properties[0].Name == nameof(PasswordResetToken.TokenHash));
        IProperty? property = entityType.FindProperty(nameof(PasswordResetToken.TokenHash));
        Assert.NotNull(property);
        Assert.True(index.IsUnique);
        Assert.Equal(64, property.GetMaxLength());
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void Model_PasswordResetTokenUsedAt_IsOptional()
    {
        IEntityType entityType = FindEntityType();
        IProperty? property = entityType.FindProperty(nameof(PasswordResetToken.UsedAt));
        Assert.NotNull(property);
        Assert.True(property.IsNullable);
    }

    [Fact]
    public void Model_PasswordResetToken_PointsToItsUser()
    {
        IEntityType entityType = FindEntityType();
        IForeignKey foreignKey = Assert.Single(entityType.GetForeignKeys());
        Assert.Equal(typeof(User), foreignKey.PrincipalEntityType.ClrType);
        Assert.Equal(nameof(PasswordResetToken.UserId), Assert.Single(foreignKey.Properties).Name);
        Assert.Equal(nameof(User.Id), Assert.Single(foreignKey.PrincipalKey.Properties).Name);
        Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
    }
}
