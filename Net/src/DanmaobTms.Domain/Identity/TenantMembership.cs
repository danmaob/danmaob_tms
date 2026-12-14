using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class TenantMembership : TenantOwnedEntity, IAudited
{
    public Guid CustomerAccountId { get; private set; }
    public Guid UserId { get; private set; }
    public bool IsActive { get; private set; }

    public TenantMembership(Tenant tenant, User user) : base(tenant.Id)
    {
        if (tenant.CustomerAccountId != user.CustomerAccountId)
        {
            throw new ArgumentException("A user can only access companies of its own customer account.", nameof(user));
        }

        CustomerAccountId = tenant.CustomerAccountId;
        UserId = user.Id;
        IsActive = true;
    }

    protected TenantMembership()
    {
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}
