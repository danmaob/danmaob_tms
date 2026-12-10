using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class Role : TenantOwnedEntity, IAudited
{
    public Role(Guid tenantId, string name, bool isSystem)
        : base(tenantId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A role requires a name.", nameof(name));
        }

        Name = name.Trim();
        IsSystem = isSystem;
    }

    protected Role()
    {
        Name = string.Empty;
    }

    public string Name { get; private set; }

    public bool IsSystem { get; private set; }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A role requires a name.", nameof(name));
        }

        if (IsSystem)
        {
            throw new InvalidOperationException("The system role cannot be renamed.");
        }

        Name = name.Trim();
    }
}
