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

public sealed class IdentityModelTests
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
    [InlineData(typeof(CustomerAccount), "CustomerAccounts")]
    [InlineData(typeof(Tenant), "Tenants")]
    [InlineData(typeof(User), "Users")]
    [InlineData(typeof(TenantMembership), "TenantMemberships")]
    [InlineData(typeof(Role), "Roles")]
    [InlineData(typeof(MembershipRole), "MembershipRoles")]
    [InlineData(typeof(RolePermission), "RolePermissions")]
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

    [Theory]
    [InlineData(typeof(TenantMembership))]
    [InlineData(typeof(Role))]
    public void Model_TenantScopedPrincipal_HasTenantAlternateKey(Type entityClrType)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Contains(entityType.GetKeys(), key => key.IsPrimaryKey() == false && key.Properties.Count == 2 && key.Properties[0].Name == "Id" && key.Properties[1].Name == "TenantId");
    }

    [Theory]
    [InlineData(typeof(Tenant), typeof(CustomerAccount), "CustomerAccountId", "Id")]
    [InlineData(typeof(User), typeof(CustomerAccount), "CustomerAccountId", "Id")]
    [InlineData(typeof(TenantMembership), typeof(Tenant), "TenantId,CustomerAccountId", "Id,CustomerAccountId")]
    [InlineData(typeof(TenantMembership), typeof(User), "UserId,CustomerAccountId", "Id,CustomerAccountId")]
    [InlineData(typeof(Role), typeof(Tenant), "TenantId", "Id")]
    [InlineData(typeof(MembershipRole), typeof(TenantMembership), "MembershipId,TenantId", "Id,TenantId")]
    [InlineData(typeof(MembershipRole), typeof(Role), "RoleId,TenantId", "Id,TenantId")]
    [InlineData(typeof(RefreshToken), typeof(User), "UserId", "Id")]
    [InlineData(typeof(RefreshToken), typeof(Tenant), "TenantId", "Id")]
    [InlineData(typeof(RolePermission), typeof(Role), "RoleId,TenantId", "Id,TenantId")]
    public void Model_Relationship_PointsToItsPrincipal(Type dependentClrType, Type principalClrType, string foreignKeyNames, string principalKeyNames)
    {
        IEntityType entityType = FindEntityType(dependentClrType);
        Assert.Contains(entityType.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == principalClrType && JoinNames(foreignKey.Properties) == foreignKeyNames && JoinNames(foreignKey.PrincipalKey.Properties) == principalKeyNames && foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
    }

    [Theory]
    [InlineData(typeof(TenantMembership), "TenantId,UserId")]
    [InlineData(typeof(Role), "TenantId,Name")]
    [InlineData(typeof(MembershipRole), "MembershipId,RoleId")]
    [InlineData(typeof(RolePermission), "RoleId,Permission")]
    public void Model_CompositeUniqueIndex_Exists(Type entityClrType, string propertyNames)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        IIndex index = entityType.GetIndexes().Single(candidate => JoinNames(candidate.Properties) == propertyNames);
        Assert.True(index.IsUnique);
    }

    [Fact]
    public void Model_RolePermissionCode_IsRequiredWithItsMaxLength()
    {
        IEntityType entityType = FindEntityType(typeof(RolePermission));
        IProperty? property = entityType.FindProperty(nameof(RolePermission.Permission));
        Assert.NotNull(property);
        Assert.False(property.IsNullable);
        Assert.Equal(RolePermission.PermissionMaxLength, property.GetMaxLength());
    }

}
