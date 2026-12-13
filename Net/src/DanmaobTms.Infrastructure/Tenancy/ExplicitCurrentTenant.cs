using System;
using DanmaobTms.Application.Tenancy;

namespace DanmaobTms.Infrastructure.Tenancy;

public sealed class ExplicitCurrentTenant : ICurrentTenant
{
    public ExplicitCurrentTenant(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("An explicit tenant requires a tenant id.", nameof(tenantId));
        }
        TenantId = tenantId;
    }

    public Guid TenantId { get; }
}
