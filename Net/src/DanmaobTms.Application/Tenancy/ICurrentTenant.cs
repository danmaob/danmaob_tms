using System;

namespace DanmaobTms.Application.Tenancy;

public interface ICurrentTenant
{
    public Guid TenantId { get; }
}
