using System;

namespace DanmaobTms.Domain.Common;

public interface ITenantOwned
{
    public Guid TenantId { get; }
}
