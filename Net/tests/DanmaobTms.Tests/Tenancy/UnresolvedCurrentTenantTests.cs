using System;
using DanmaobTms.Infrastructure.Tenancy;
using Xunit;

namespace DanmaobTms.Tests.Tenancy;

public sealed class UnresolvedCurrentTenantTests
{
    [Fact]
    public void TenantId_Read_ThrowsInvalidOperationException()
    {
        UnresolvedCurrentTenant currentTenant = new UnresolvedCurrentTenant();

        Assert.Throws<InvalidOperationException>(() => currentTenant.TenantId);
    }
}
