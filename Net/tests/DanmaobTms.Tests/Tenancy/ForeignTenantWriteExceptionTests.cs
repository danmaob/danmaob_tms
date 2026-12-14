using System;
using DanmaobTms.Application.Tenancy;
using Xunit;

namespace DanmaobTms.Tests.Tenancy;

public sealed class ForeignTenantWriteExceptionTests
{
    [Fact]
    public void Constructor_Default_UsesTheMessageOfTheWriteBarrier()
    {
        ForeignTenantWriteException exception = new ForeignTenantWriteException();
        Assert.Equal("A company entity can only be saved by its own company.", exception.Message);
        Assert.Null(exception.InnerException);
        Assert.IsAssignableFrom<InvalidOperationException>(exception);
    }
}
