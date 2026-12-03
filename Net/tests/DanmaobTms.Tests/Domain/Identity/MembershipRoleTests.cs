using System;
using Xunit;
using DanmaobTms.Domain.Identity;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class MembershipRoleTests
{
    private static readonly Guid AccountA = Guid.Parse("0f1a2b3c-4d5e-4f6a-9b7c-8d9e0f1a2b3c");

    [Fact]
    public void Constructor_SameCompany_KeepsMembershipAndRole()
    {
        Tenant tenant = new(AccountA, "TDB010101AB1", "Transportes del Bajio SA de CV");
        User user = new(AccountA, "ana.lopez@ejemplo.mx", "Ana Lopez");
        TenantMembership membership = new(tenant, user);
        Role role = new(tenant.Id, "Trafico", false);
        MembershipRole assignment = new(membership, role);

        Assert.Equal(tenant.Id, assignment.TenantId);
        Assert.Equal(membership.Id, assignment.MembershipId);
        Assert.Equal(role.Id, assignment.RoleId);
    }

    [Fact]
    public void Constructor_RoleOfAnotherCompany_ThrowsArgumentException()
    {
        Tenant tenant = new(AccountA, "TDB010101AB1", "Transportes del Bajio SA de CV");
        Tenant otherTenant = new(AccountA, "OTR020202CD2", "Otra Empresa SA de CV");
        User user = new(AccountA, "ana.lopez@ejemplo.mx", "Ana Lopez");
        TenantMembership membership = new(tenant, user);
        Role role = new(otherTenant.Id, "Trafico", false);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new MembershipRole(membership, role));

        Assert.Equal("role", exception.ParamName);
        Assert.StartsWith("A role can only be assigned within its own company.", exception.Message);
    }
}
