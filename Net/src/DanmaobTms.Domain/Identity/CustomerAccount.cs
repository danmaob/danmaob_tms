using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class CustomerAccount : Entity
{
    public CustomerAccount(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A customer account requires a name.", nameof(name));
        }

        Name = name.Trim();
        IsActive = true;
    }

    protected CustomerAccount()
    {
        Name = string.Empty;
    }

    public string Name { get; private set; }

    public bool IsActive { get; private set; }

    public void Deactivate()
    {
        IsActive = false;
    }
}
