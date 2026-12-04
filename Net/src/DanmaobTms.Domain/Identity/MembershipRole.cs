using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class MembershipRole : TenantOwnedEntity, IAudited
{
    public MembershipRole(TenantMembership membership, Role role) : base(membership.TenantId)
    {
        if (membership.TenantId != role.TenantId)
        {
            throw new ArgumentException("A role can only be assigned within its own company.", nameof(role));
        }

        MembershipId = membership.Id;
        RoleId = role.Id;
    }

    protected MembershipRole()
    {
    }

    public Guid MembershipId { get; private set; }

    public Guid RoleId { get; private set; }
}
