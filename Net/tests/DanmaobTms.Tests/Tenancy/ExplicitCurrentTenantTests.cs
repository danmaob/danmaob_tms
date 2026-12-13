using System;
using DanmaobTms.Infrastructure.Tenancy;
using Xunit;

namespace DanmaobTms.Tests.Tenancy;

public sealed class ExplicitCurrentTenantTests
{
    [Fact]
    public void TenantId_Read_ReturnsTheGivenTenant()
    {
        Guid tenantId = Guid.Parse("7d8e9f0a-1b2c-4d3e-8f4a-5b6c7d8e9f0a");
        ExplicitCurrentTenant currentTenant = new ExplicitCurrentTenant(tenantId);
        Assert.Equal(tenantId, currentTenant.TenantId);
    }

    [Fact]
    public void Constructor_EmptyTenant_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new ExplicitCurrentTenant(Guid.Empty));
        Assert.Equal("tenantId", exception.ParamName);
        Assert.StartsWith("An explicit tenant requires a tenant id.", exception.Message);
    }
}
