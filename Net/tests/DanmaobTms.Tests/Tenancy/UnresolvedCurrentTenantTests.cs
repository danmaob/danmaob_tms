using System;
using DanmaobTms.Infrastructure.Tenancy;
using Xunit;

namespace DanmaobTms.Tests.Tenancy;

public sealed class UnresolvedCurrentTenantTests
{
    [Fact]
    public void TenantId_Read_ThrowsInvalidOperationException()
    {
        // Arrange
        UnresolvedCurrentTenant currentTenant = new UnresolvedCurrentTenant();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => currentTenant.TenantId);
    }
}
