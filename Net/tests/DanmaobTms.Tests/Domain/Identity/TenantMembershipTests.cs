using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class TenantMembershipTests
{
    private static readonly Guid AccountA = Guid.Parse("7c8d9e0f-1a2b-4c3d-8e4f-5a6b7c8d9e0f");
    private static readonly Guid AccountB = Guid.Parse("8d9e0f1a-2b3c-4d4e-9f5a-6b7c8d9e0f1a");

    [Fact]
    public void Constructor_SameAccount_KeepsTenantUserAndAccount()
    {
        Tenant tenant = new(AccountA, "TDB010101AB1", "Transportes del Bajio SA de CV");
        User user = new(AccountA, "ana.lopez@ejemplo.mx", "Ana Lopez");
        TenantMembership membership = new(tenant, user);

        Assert.Equal(tenant.Id, membership.TenantId);
        Assert.Equal(user.Id, membership.UserId);
        Assert.Equal(AccountA, membership.CustomerAccountId);
        Assert.True(membership.IsActive);
        Assert.NotEqual(Guid.Empty, membership.Id);
    }

    [Fact]
    public void Constructor_UserOfAnotherAccount_ThrowsArgumentException()
    {
        Tenant tenant = new(AccountA, "TDB010101AB1", "Transportes del Bajio SA de CV");
        User user = new(AccountB, "ana.lopez@ejemplo.mx", "Ana Lopez");

        ArgumentException exception = Assert.Throws<ArgumentException>(() => new TenantMembership(tenant, user));

        Assert.Equal("user", exception.ParamName);
        Assert.StartsWith("A user can only access companies of its own customer account.", exception.Message);
    }

    [Fact]
    public void Deactivate_ActiveMembership_BecomesInactive()
    {
        Tenant tenant = new(AccountA, "TDB010101AB1", "Transportes del Bajio SA de CV");
        User user = new(AccountA, "ana.lopez@ejemplo.mx", "Ana Lopez");
        TenantMembership membership = new(tenant, user);
        membership.Deactivate();

        Assert.False(membership.IsActive);
    }
}
