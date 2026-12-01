using System;
using DanmaobTms.Domain.Common;
using Xunit;

namespace DanmaobTms.Tests.Domain.Common;

public sealed class TenantOwnedEntityTests
{
    private static readonly Guid TenantA = Guid.Parse("8f2c6a1e-3b4d-4c5e-9f60-718293a4b5c6");

    private sealed class SampleTenantEntity : TenantOwnedEntity
    {
        public SampleTenantEntity(Guid tenantId) : base(tenantId)
        {
        }
    }

    [Fact]
    public void Constructor_ValidTenant_KeepsTenantIdAndId()
    {
        SampleTenantEntity entity = new SampleTenantEntity(TenantA);
        ITenantOwned tenantOwned = (ITenantOwned)entity;

        Assert.Equal(TenantA, entity.TenantId);
        Assert.Equal(TenantA, tenantOwned.TenantId);
        Assert.NotEqual(Guid.Empty, entity.Id);
    }

    [Fact]
    public void Constructor_EmptyTenant_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new SampleTenantEntity(Guid.Empty));

        Assert.Equal("tenantId", exception.ParamName);
    }
}
