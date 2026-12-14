using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class TenantMembershipActivationTests
{
    [Fact]
    public void Activate_DeactivatedMembership_MakesItActive()
    {
        CustomerAccount account = new CustomerAccount("Transportes Ana");
        Tenant tenant = new Tenant(account.Id, "TAN010101AB1", "Transportes Ana SA de CV");
        User user = new User(account.Id, "ana@example.com", "Ana");
        TenantMembership membership = new TenantMembership(tenant, user);
        membership.Deactivate();
        membership.Activate();
        Assert.True(membership.IsActive);
    }

    [Fact]
    public void Activate_ActiveMembership_KeepsItActive()
    {
        CustomerAccount account = new CustomerAccount("Transportes Ana");
        Tenant tenant = new Tenant(account.Id, "TAN010101AB1", "Transportes Ana SA de CV");
        User user = new User(account.Id, "ana@example.com", "Ana");
        TenantMembership membership = new TenantMembership(tenant, user);
        membership.Activate();
        Assert.True(membership.IsActive);
    }
}
