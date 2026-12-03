using System;

namespace DanmaobTms.Application.Tenancy;

public sealed class TenantNotResolvedException : InvalidOperationException
{
    public const string DefaultMessage = "No active tenant has been resolved for this request.";

    public TenantNotResolvedException() : base(DefaultMessage)
    {
    }
}
