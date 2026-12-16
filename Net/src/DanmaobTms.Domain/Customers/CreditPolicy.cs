using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Customers;

public class CreditPolicy : TenantOwnedEntity, IAudited

{
    public CreditPolicy(Guid tenantId, int defaultCreditDays) : base(tenantId)
    {
        if (CustomerRules.IsValidCreditDays(defaultCreditDays) == false)
        {
            throw new ArgumentException("The credit days go from 0 to 365.", nameof(defaultCreditDays));
        }

        DefaultCreditDays = defaultCreditDays;
    }

    protected CreditPolicy()
    {
    }

    public int DefaultCreditDays { get; private set; }

    public void ChangeDefaultCreditDays(int defaultCreditDays)
    {
        if (CustomerRules.IsValidCreditDays(defaultCreditDays) == false)
        {
            throw new ArgumentException("The credit days go from 0 to 365.", nameof(defaultCreditDays));
        }

        DefaultCreditDays = defaultCreditDays;
    }
}
