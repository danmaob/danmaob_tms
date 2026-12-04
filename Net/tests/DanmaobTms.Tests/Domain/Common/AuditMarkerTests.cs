using System;
using System.Reflection;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Common;
using Xunit;

namespace DanmaobTms.Tests.Domain.Common;

public sealed class AuditMarkerTests
{
    [Fact]
    public void SensitiveDataAttribute_TargetsOnlyProperties()
    {
        AttributeUsageAttribute? usage = typeof(SensitiveDataAttribute).GetCustomAttribute<AttributeUsageAttribute>();
        Assert.NotNull(usage);
        Assert.Equal(AttributeTargets.Property, usage.ValidOn);
        Assert.False(usage.AllowMultiple);
        Assert.True(usage.Inherited);
    }

    [Fact]
    public void IAudited_DeclaresOnlyTheId()
    {
        PropertyInfo property = Assert.Single(typeof(IAudited).GetProperties());
        Assert.Equal("Id", property.Name);
        Assert.Equal(typeof(Guid), property.PropertyType);
    }

    [Fact]
    public void AuditOperation_HasTheThreeOperations()
    {
        AuditOperation[] values = Enum.GetValues<AuditOperation>();
        Assert.Equal(3, values.Length);
        Assert.Equal(1, (int)AuditOperation.Created);
        Assert.Equal(2, (int)AuditOperation.Modified);
        Assert.Equal(3, (int)AuditOperation.Deleted);
    }
}
