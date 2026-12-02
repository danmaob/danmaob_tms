using System;
using DanmaobTms.Application.Tenancy;

namespace DanmaobTms.Infrastructure.Tenancy;

public sealed class UnresolvedCurrentTenant : ICurrentTenant
{
    public Guid TenantId => throw new InvalidOperationException("No active tenant has been resolved for this request.");
}
