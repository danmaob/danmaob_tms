using System;

namespace DanmaobTms.Application.Tenancy;

public sealed class ForeignTenantWriteException : InvalidOperationException
{
    public const string DefaultMessage = "A company entity can only be saved by its own company.";

    public ForeignTenantWriteException() : base(DefaultMessage)
    {
    }
}
