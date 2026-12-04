using System;
using DanmaobTms.Domain.Common;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class AuditedIdentityTests
{
    [Theory]
    [InlineData(typeof(Tenant))]
    [InlineData(typeof(User))]
    [InlineData(typeof(TenantMembership))]
    [InlineData(typeof(Role))]
    [InlineData(typeof(MembershipRole))]
    public void IdentityEntity_IsAudited(Type entityClrType)
    {
        Assert.True(typeof(IAudited).IsAssignableFrom(entityClrType));
    }

    [Fact]
    public void CustomerAccount_IsNotAudited()
    {
        Assert.False(typeof(IAudited).IsAssignableFrom(typeof(CustomerAccount)));
    }
}
