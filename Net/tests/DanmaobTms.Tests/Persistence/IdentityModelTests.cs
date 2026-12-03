using System;
using System.Linq;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class IdentityModelTests
{
    private static IEntityType FindEntityType(Type entityClrType)
    {
        DbContextOptions<TmsDbContext> options = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using TmsDbContext context = new TmsDbContext(options, new UnresolvedCurrentTenant());
        IModel model = context.GetService<IDesignTimeModel>().Model;
        IEntityType? entityType = model.FindEntityType(entityClrType);
        Assert.NotNull(entityType);
        return entityType;
    }

    [Theory]
    [InlineData(typeof(CustomerAccount), "CustomerAccounts")]
    [InlineData(typeof(Tenant), "Tenants")]
    [InlineData(typeof(User), "Users")]
    public void Model_IdentityEntity_MapsToItsTable(Type entityClrType, string tableName)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Equal(tableName, entityType.GetTableName());
    }

    [Fact]
    public void Model_UserEmail_HasUniqueIndex()
    {
        IEntityType entityType = FindEntityType(typeof(User));
        IIndex index = entityType.GetIndexes().Single(candidate => candidate.Properties.Count == 1 && candidate.Properties[0].Name == nameof(User.Email));
        Assert.True(index.IsUnique);
        Assert.Null(index.GetFilter());
    }

    [Fact]
    public void Model_TenantRfc_IsUniqueAmongActiveTenants()
    {
        IEntityType entityType = FindEntityType(typeof(Tenant));
        IIndex index = entityType.GetIndexes().Single(candidate => candidate.Properties.Count == 1 && candidate.Properties[0].Name == nameof(Tenant.Rfc));
        Assert.True(index.IsUnique);
        Assert.Equal("[IsActive] = 1", index.GetFilter());
    }

    [Theory]
    [InlineData(typeof(Tenant))]
    [InlineData(typeof(User))]
    public void Model_AccountScopedEntity_HasAccountAlternateKey(Type entityClrType)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Contains(entityType.GetKeys(), key => key.IsPrimaryKey() == false && key.Properties.Count == 2 && key.Properties[0].Name == "Id" && key.Properties[1].Name == "CustomerAccountId");
    }

}
