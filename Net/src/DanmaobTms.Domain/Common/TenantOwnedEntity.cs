using System;

namespace DanmaobTms.Domain.Common;

public abstract class TenantOwnedEntity : Entity, ITenantOwned
{
    protected TenantOwnedEntity()
    {
    }

    protected TenantOwnedEntity(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("A company entity requires a tenant id.", nameof(tenantId));
        }

        TenantId = tenantId;
    }

    public Guid TenantId { get; }
}
