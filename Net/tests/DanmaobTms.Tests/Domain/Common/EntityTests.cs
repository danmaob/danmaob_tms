using System;
using Xunit;

namespace DanmaobTms.Tests.Domain.Common;

public sealed class EntityTests
{
    private sealed class SampleEntity : DanmaobTms.Domain.Common.Entity
    {
    }

    [Fact]
    public void Constructor_NewEntity_HasNonEmptyId()
    {
        SampleEntity entity = new SampleEntity();

        Assert.NotEqual(Guid.Empty, entity.Id);
    }

    [Fact]
    public void Constructor_TwoEntities_HaveDifferentIds()
    {
        SampleEntity entity1 = new SampleEntity();
        SampleEntity entity2 = new SampleEntity();

        Assert.NotEqual(entity1.Id, entity2.Id);
    }
}
