using System;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class CompanyModelTests
{
    private static IProperty FindTenantProperty(string propertyName)
    {
        DbContextOptions<TmsDbContext> options = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using TmsDbContext context = new TmsDbContext(options, new UnresolvedCurrentTenant(), new SystemCurrentUser(), TimeProvider.System);
        IModel model = context.GetService<IDesignTimeModel>().Model;
        IEntityType? entityType = model.FindEntityType(typeof(Tenant));
        Assert.NotNull(entityType);
        IProperty? property = entityType.FindProperty(propertyName);
        Assert.NotNull(property);
        return property;
    }

    [Fact]
    public void Model_TimeZone_IsRequiredWithMexicoCityAsDefault()
    {
        IProperty property = FindTenantProperty(nameof(Tenant.TimeZoneId));
        Assert.False(property.IsNullable);
        Assert.Equal(64, property.GetMaxLength());
        Assert.Equal("America/Mexico_City", property.GetDefaultValue());
    }

    [Fact]
    public void Model_TaxRegime_IsOptionalWithThreeCharacters()
    {
        IProperty property = FindTenantProperty(nameof(Tenant.TaxRegime));
        Assert.True(property.IsNullable);
        Assert.Equal(3, property.GetMaxLength());
    }

    [Fact]
    public void Model_FiscalPostalCode_IsOptionalWithFiveCharacters()
    {
        IProperty property = FindTenantProperty(nameof(Tenant.FiscalPostalCode));
        Assert.True(property.IsNullable);
        Assert.Equal(5, property.GetMaxLength());
    }
}
