using System;
using Xunit;
using DanmaobTms.Application.Tenancy;

namespace DanmaobTms.Tests.Tenancy;

public sealed class TenantNotResolvedExceptionTests
{
    [Fact]
    public void Constructor_Default_UsesDefaultMessage()
    {
        TenantNotResolvedException exception = new();

        Assert.Equal("No active tenant has been resolved for this request.", exception.Message);
        Assert.Null(exception.InnerException);
    }
}
