using System;
using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class UnitModelTests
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

    [Fact]
    public void Model_Unit_MapsToItsTable()
    {
        IEntityType entityType = FindEntityType(typeof(Unit));
        Assert.Equal("Units", entityType.GetTableName());
    }

    [Fact]
    public void Model_Relationship_PointsToTheTenant()
    {
        IEntityType entityType = FindEntityType(typeof(Unit));
        Assert.Contains(entityType.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Tenant) && JoinNames(foreignKey.Properties) == "TenantId" && JoinNames(foreignKey.PrincipalKey.Properties) == "Id" && foreignKey.DeleteBehavior == DeleteBehavior.Restrict);
    }

    [Fact]
    public void Model_Unit_HasAUniqueEconomicNumberAmongTheActiveUnits()
    {
        IEntityType entityType = FindEntityType(typeof(Unit));
        IIndex index = entityType.GetIndexes().Single(candidate => JoinNames(candidate.Properties) == "TenantId,EconomicNumber");
        Assert.True(index.IsUnique);
        Assert.Equal("[IsActive] = 1", index.GetFilter());
    }

    [Fact]
    public void Model_Weight_HasTwoDecimals()
    {
        IEntityType entityType = FindEntityType(typeof(Unit));
        IProperty? property = entityType.FindProperty("WeightTons");
        Assert.NotNull(property);
        Assert.Equal(5, property.GetPrecision());
        Assert.Equal(2, property.GetScale());
    }

    [Theory]
    [InlineData("EconomicNumber", 20, false)]
    [InlineData("Brand", 50, true)]
    [InlineData("PermitType", 50, false)]
    [InlineData("PermitNumber", 50, false)]
    [InlineData("VehicleConfiguration", 50, false)]
    [InlineData("Plate", 7, false)]
    [InlineData("LiabilityInsurer", 50, false)]
    [InlineData("LiabilityPolicy", 30, false)]
    [InlineData("EnvironmentalPolicy", 30, true)]
    [InlineData("LessorName", 254, true)]
    [InlineData("LessorRfc", 13, true)]
    [InlineData("LessorTaxResidence", 3, true)]
    [InlineData("LessorTransportPart", 50, true)]
    public void Model_UnitText_HasItsMaxLength(string propertyName, int maxLength, bool isNullable)
    {
        IEntityType entityType = FindEntityType(typeof(Unit));
        IProperty? property = entityType.FindProperty(propertyName);
        Assert.NotNull(property);
        Assert.Equal(maxLength, property.GetMaxLength());
        Assert.Equal(isNullable, property.IsNullable);
    }
}
