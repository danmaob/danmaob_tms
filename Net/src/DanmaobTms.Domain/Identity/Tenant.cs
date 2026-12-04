using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class Tenant : Entity, IAudited
{
    public Guid CustomerAccountId { get; private set; }
    public string Rfc { get; private set; }
    public string LegalName { get; private set; }
    public bool IsActive { get; private set; }

    public Tenant(Guid customerAccountId, string rfc, string legalName)
    {
        if (customerAccountId == Guid.Empty)
        {
            throw new ArgumentException("A company requires a customer account.", nameof(customerAccountId));
        }

        if (string.IsNullOrWhiteSpace(rfc))
        {
            throw new ArgumentException("A company requires an RFC.", nameof(rfc));
        }

        string normalizedRfc = rfc.Trim().ToUpperInvariant();

        if (normalizedRfc.Length != 12 && normalizedRfc.Length != 13)
        {
            throw new ArgumentException("An RFC has 12 or 13 characters.", nameof(rfc));
        }

        if (string.IsNullOrWhiteSpace(legalName))
        {
            throw new ArgumentException("A company requires a legal name.", nameof(legalName));
        }

        CustomerAccountId = customerAccountId;
        Rfc = normalizedRfc;
        LegalName = legalName.Trim();
        IsActive = true;
    }

    protected Tenant()
    {
        Rfc = string.Empty;
        LegalName = string.Empty;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
