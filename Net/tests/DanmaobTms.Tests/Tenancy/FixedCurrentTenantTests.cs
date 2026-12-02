using System;
using DanmaobTms.Tests.Tenancy;
using Xunit;

namespace DanmaobTms.Tests.Tenancy;

public sealed class FixedCurrentTenantTests
{
    [Fact]
    public void TenantId_Read_ReturnsTheGivenTenant()
    {
        Guid tenantId = Guid.Parse("3c9d2e7f-5a1b-4c8d-9e0f-1a2b3c4d5e6f");
        FixedCurrentTenant currentTenant = new FixedCurrentTenant(tenantId);

        Assert.Equal(tenantId, currentTenant.TenantId);
    }

    [Fact]
    public void Constructor_EmptyTenant_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new FixedCurrentTenant(Guid.Empty));

        Assert.Equal("tenantId", exception.ParamName);
        Assert.StartsWith("A fixed tenant requires a tenant id.", exception.Message);
    }
}
