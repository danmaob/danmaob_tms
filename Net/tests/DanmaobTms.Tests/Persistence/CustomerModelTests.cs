using System;
using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class CustomerModelTests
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
    [InlineData(typeof(Customer), "Customers")]
    [InlineData(typeof(CustomerContact), "CustomerContacts")]
    [InlineData(typeof(CustomerAddress), "CustomerAddresses")]
    [InlineData(typeof(CreditPolicy), "CreditPolicies")]
    public void Model_CustomerEntity_MapsToItsTable(Type entityClrType, string tableName)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Equal(tableName, entityType.GetTableName());
    }

    [Theory]
    [InlineData(typeof(Customer))]
    [InlineData(typeof(CreditPolicy))]
    public void Model_Relationship_PointsToTheTenant(Type entityClrType)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Contains(entityType.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Tenant) && JoinNames(foreignKey.Properties) == "TenantId" && JoinNames(foreignKey.PrincipalKey.Properties) == "Id" && foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
    }

    [Theory]
    [InlineData(typeof(CustomerContact))]
    [InlineData(typeof(CustomerAddress))]
    public void Model_Relationship_PointsToTheCustomerOfTheSameCompany(Type entityClrType)
    {
        IEntityType entityType = FindEntityType(entityClrType);
        Assert.Contains(entityType.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Customer) && JoinNames(foreignKey.Properties) == "CustomerId,TenantId" && JoinNames(foreignKey.PrincipalKey.Properties) == "Id,TenantId" && foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
    }

    [Fact]
    public void Model_Customer_HasAUniqueRfcExceptTheGenericOnes()
    {
        IEntityType entityType = FindEntityType(typeof(Customer));
        IIndex index = entityType.GetIndexes().Single(candidate => JoinNames(candidate.Properties) == "TenantId,Rfc");
        Assert.True(index.IsUnique);
        Assert.Equal("[IsActive] = 1 AND [Rfc] <> 'XEXX010101000' AND [Rfc] <> 'XAXX010101000'", index.GetFilter());
    }

    [Fact]
    public void Model_Customer_HasAnIndexByLegalName()
    {
        IEntityType entityType = FindEntityType(typeof(Customer));
        IIndex index = entityType.GetIndexes().Single(candidate => JoinNames(candidate.Properties) == "TenantId,LegalName");
        Assert.False(index.IsUnique);
    }

    [Fact]
    public void Model_CreditPolicy_IsUniquePerCompany()
    {
        IEntityType entityType = FindEntityType(typeof(CreditPolicy));
        IIndex index = entityType.GetIndexes().Single(candidate => JoinNames(candidate.Properties) == "TenantId");
        Assert.True(index.IsUnique);
        Assert.Null(index.GetFilter());
    }

    [Theory]
    [InlineData("Rfc", 13, false)]
    [InlineData("LegalName", 300, false)]
    [InlineData("TaxRegime", 3, false)]
    [InlineData("FiscalPostalCode", 5, false)]
    [InlineData("CfdiUse", 3, true)]
    [InlineData("TaxResidence", 3, true)]
    [InlineData("ForeignTaxId", 40, true)]
    public void Model_CustomerText_HasItsMaxLength(string propertyName, int maxLength, bool isNullable)
    {
        IEntityType entityType = FindEntityType(typeof(Customer));
        IProperty? property = entityType.FindProperty(propertyName);
        Assert.NotNull(property);
        Assert.Equal(maxLength, property.GetMaxLength());
        Assert.Equal(isNullable, property.IsNullable);
    }

    [Theory]
    [InlineData("Name", 200, false)]
    [InlineData("Email", 256, true)]
    [InlineData("Phone", 30, true)]
    public void Model_ContactText_HasItsMaxLength(string propertyName, int maxLength, bool isNullable)
    {
        IEntityType entityType = FindEntityType(typeof(CustomerContact));
        IProperty? property = entityType.FindProperty(propertyName);
        Assert.NotNull(property);
        Assert.Equal(maxLength, property.GetMaxLength());
        Assert.Equal(isNullable, property.IsNullable);
    }

    [Theory]
    [InlineData("Name", 100, false)]
    [InlineData("PostalCode", 5, false)]
    [InlineData("Street", 100, true)]
    [InlineData("ExteriorNumber", 30, true)]
    [InlineData("State", 100, true)]
    public void Model_AddressText_HasItsMaxLength(string propertyName, int maxLength, bool isNullable)
    {
        IEntityType entityType = FindEntityType(typeof(CustomerAddress));
        IProperty? property = entityType.FindProperty(propertyName);
        Assert.NotNull(property);
        Assert.Equal(maxLength, property.GetMaxLength());
        Assert.Equal(isNullable, property.IsNullable);
    }
}
