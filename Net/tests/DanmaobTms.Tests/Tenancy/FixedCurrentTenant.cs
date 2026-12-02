using System;
using DanmaobTms.Application.Tenancy;

namespace DanmaobTms.Tests.Tenancy;

public sealed class FixedCurrentTenant : ICurrentTenant
{
    public FixedCurrentTenant(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("A fixed tenant requires a tenant id.", nameof(tenantId));
        }

        TenantId = tenantId;
    }

    public Guid TenantId { get; }
}
